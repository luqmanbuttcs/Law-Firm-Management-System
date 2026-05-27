using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.LawyerUI
{
    /// <summary>
    /// Displays a list of active lawyers with search, add, edit, and deactivate functionality.
    /// Admin-only form — callers should verify role before showing.
    /// </summary>
    public partial class LawyerListForm : Form
    {
        private readonly ILawyerRepository lawyerRepository;
        private List<LawyerBL> currentLawyers;

        /// <summary>
        /// Initializes the form and gets the lawyer repository via ObjectHandler.
        /// </summary>
        public LawyerListForm()
        {
            InitializeComponent();
            lawyerRepository = ObjectHandler.GetLawyerRepository();
            currentLawyers = new List<LawyerBL>();
        }

        /// <summary>
        /// Loads lawyers when the form opens.
        /// </summary>
        private void LawyerListForm_Load(object sender, EventArgs e)
        {
            LoadLawyers();
        }

        /// <summary>
        /// Fetches all active lawyers and binds them to the grid.
        /// </summary>
        private void LoadLawyers()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                currentLawyers = lawyerRepository.GetAllActiveLawyers();
                BindGrid(currentLawyers);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading lawyers: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        /// <summary>
        /// Binds a list of lawyers to the DataGridView.
        /// </summary>
        private void BindGrid(List<LawyerBL> lawyers)
        {
            dgvLawyers.Rows.Clear();
            foreach (var lawyer in lawyers)
            {
                dgvLawyers.Rows.Add(
                    lawyer.GetLawyerID(),
                    lawyer.GetName(),
                    lawyer.GetEmail(),
                    lawyer.GetSpecialization(),
                    lawyer.GetBarNumber(),
                    lawyer.GetHourlyRate()
                );
            }
        }

        /// <summary>
        /// Filters the list based on search box text (by name or specialization).
        /// </summary>
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadLawyers();
            }
            else
            {
                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    currentLawyers = lawyerRepository.SearchLawyers(keyword);
                    BindGrid(currentLawyers);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching lawyers: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        /// <summary>
        /// Opens the AddEditLawyerForm in Add mode.
        /// </summary>
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            AddEditLawyerForm addForm = new AddEditLawyerForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadLawyers();
            }
        }

        /// <summary>
        /// Opens the AddEditLawyerForm in Edit mode for the selected lawyer.
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedLawyer();
        }

        /// <summary>
        /// Double-clicking a row edits the lawyer.
        /// </summary>
        private void dgvLawyers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedLawyer();
            }
        }

        /// <summary>
        /// Helper to get the selected lawyer ID and open the edit form.
        /// </summary>
        private void EditSelectedLawyer()
        {
            if (dgvLawyers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a lawyer to edit.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int lawyerID = Convert.ToInt32(dgvLawyers.SelectedRows[0].Cells["colLawyerID"].Value);

            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            LawyerBL lawyerToEdit = null;
            try
            {
                lawyerToEdit = lawyerRepository.GetLawyerByID(lawyerID);
            }
            catch (Exception ex)
            {
                this.Cursor = originalCursor;
                MessageBox.Show("Error retrieving lawyer: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.Cursor = originalCursor;

            if (lawyerToEdit != null)
            {
                AddEditLawyerForm editForm = new AddEditLawyerForm(lawyerToEdit);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadLawyers();
                }
            }
            else
            {
                MessageBox.Show("Lawyer not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Deactivates the selected lawyer after confirmation.
        /// </summary>
        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (dgvLawyers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a lawyer to deactivate.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int lawyerID = Convert.ToInt32(dgvLawyers.SelectedRows[0].Cells["colLawyerID"].Value);
            string lawyerName = dgvLawyers.SelectedRows[0].Cells["colName"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to deactivate lawyer '{lawyerName}'?",
                "Confirm Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (lawyerRepository.DeactivateLawyer(lawyerID))
                    {
                        MessageBox.Show("Lawyer deactivated successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadLawyers();
                    }
                    else
                    {
                        MessageBox.Show("Failed to deactivate lawyer.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deactivating lawyer: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        /// <summary>
        /// Refreshes the lawyer list.
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadLawyers();
        }
    }
}
