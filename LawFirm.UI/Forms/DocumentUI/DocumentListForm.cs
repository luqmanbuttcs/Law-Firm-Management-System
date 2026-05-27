using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.DocumentUI
{
    /// <summary>
    /// Displays documents for a specific case with upload, open, delete, and category filtering.
    /// </summary>
    public partial class DocumentListForm : Form
    {
        private readonly IDocumentRepository documentRepository;
        private readonly IDocumentStorageService storageService;
        private readonly int caseID;
        private readonly string caseNumber;
        private readonly int loggedInUserID;
        private List<DocumentBL> allDocuments;

        /// <summary>
        /// Initializes the document list for a specific case.
        /// </summary>
        /// <param name="caseID">The case to show documents for.</param>
        /// <param name="caseNumber">The case number for display.</param>
        /// <param name="loggedInUserID">The current user's ID for upload attribution.</param>
        public DocumentListForm(int caseID, string caseNumber, int loggedInUserID)
        {
            InitializeComponent();
            documentRepository = ObjectHandler.GetDocumentRepository();
            storageService = ObjectHandler.GetDocumentStorageService();
            this.caseID = caseID;
            this.caseNumber = caseNumber;
            this.loggedInUserID = loggedInUserID;
            this.Text = $"Documents — Case {caseNumber}";
            lblTitle.Text = $"Documents for {caseNumber}";
            allDocuments = new List<DocumentBL>();
        }

        private void DocumentListForm_Load(object sender, EventArgs e)
        {
            cmbCategory.SelectedIndex = 0; // "All"
            LoadDocuments();
        }

        /// <summary>
        /// Loads all documents for this case from the repository.
        /// </summary>
        private void LoadDocuments()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                allDocuments = documentRepository.GetDocumentsByCase(caseID);
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading documents: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        /// <summary>
        /// Applies the category filter to the loaded documents.
        /// </summary>
        private void ApplyFilter()
        {
            string filter = cmbCategory.SelectedItem?.ToString() ?? "All";
            var filtered = allDocuments.AsEnumerable();

            if (filter != "All")
                filtered = filtered.Where(d => d.GetCategory() == filter);

            BindGrid(filtered.ToList());
        }

        private void BindGrid(List<DocumentBL> docs)
        {
            dgvDocuments.Rows.Clear();
            foreach (var doc in docs)
            {
                dgvDocuments.Rows.Add(
                    doc.GetDocumentID(),
                    doc.GetFileName(),
                    doc.GetCategory(),
                    doc.GetUploadedByName(),
                    doc.GetUploadedAt()
                );
            }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        /// <summary>
        /// Opens a file dialog, saves the file via IDocumentStorageService,
        /// then inserts metadata via IDocumentRepository.
        /// </summary>
        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Document to Upload";
                ofd.Filter = "Documents|*.pdf;*.docx;*.xlsx;*.png;*.jpg;*.jpeg;*.txt|All Files|*.*";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() != DialogResult.OK) return;

                // Ask for category
                string category = PromptCategory();
                if (category == null) return;

                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    // Save to disk
                    string storedPath = storageService.SaveFile(ofd.FileName, caseID);
                    if (string.IsNullOrEmpty(storedPath))
                    {
                        MessageBox.Show("Failed to save file to disk.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Save metadata
                    DocumentBL doc = new DocumentBL(
                        caseID,
                        Path.GetFileName(storedPath),
                        storedPath,
                        loggedInUserID,
                        category
                    );

                    if (documentRepository.UploadDocument(doc))
                    {
                        MessageBox.Show("Document uploaded successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDocuments();
                    }
                    else
                    {
                        // Cleanup: remove file if DB insert failed
                        storageService.DeleteFile(storedPath);
                        MessageBox.Show("Failed to save document record.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error uploading document: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        /// <summary>
        /// Opens the selected document with the system default application.
        /// </summary>
        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (dgvDocuments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a document.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int docID = Convert.ToInt32(dgvDocuments.SelectedRows[0].Cells["colDocumentID"].Value);
            
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            DocumentBL doc = null;
            try
            {
                doc = documentRepository.GetDocumentByID(docID);
            }
            catch (Exception ex)
            {
                this.Cursor = originalCursor;
                MessageBox.Show("Error retrieving document: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.Cursor = originalCursor;

            if (doc == null || !storageService.FileExists(doc.GetFilePath()))
            {
                MessageBox.Show("File not found on disk.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = doc.GetFilePath(),
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening file: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Deletes the selected document (record + file) after confirmation.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDocuments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a document.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int docID = Convert.ToInt32(dgvDocuments.SelectedRows[0].Cells["colDocumentID"].Value);
            string fileName = dgvDocuments.SelectedRows[0].Cells["colFileName"].Value.ToString();

            if (MessageBox.Show($"Delete document '{fileName}'?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (documentRepository.DeleteDocument(docID))
                    {
                        MessageBox.Show("Document deleted.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDocuments();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete document.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting document: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Prompts the user to pick a document category. Returns null on cancel.
        /// </summary>
        private string PromptCategory()
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 350;
                prompt.Height = 170;
                prompt.Text = "Select Category";
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label lbl = new Label() { Left = 20, Top = 15, Text = "Document Category:", AutoSize = true };
                ComboBox cmb = new ComboBox()
                {
                    Left = 20, Top = 40, Width = 290,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmb.Items.AddRange(new object[] { "Contract", "Evidence", "Pleading", "Correspondence", "Other" });
                cmb.SelectedIndex = 0;

                Button ok = new Button()
                {
                    Text = "OK", Left = 130, Top = 85, Width = 80,
                    DialogResult = DialogResult.OK
                };
                prompt.AcceptButton = ok;

                prompt.Controls.Add(lbl);
                prompt.Controls.Add(cmb);
                prompt.Controls.Add(ok);

                if (prompt.ShowDialog() == DialogResult.OK)
                    return cmb.SelectedItem.ToString();
            }
            return null;
        }
    }
}
