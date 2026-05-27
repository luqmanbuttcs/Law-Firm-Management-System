using System;
using System.Windows.Forms;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Forms.CaseUI;
using LawFirm.UI.Forms.ClientUI;
using LawFirm.UI.Forms.LawyerUI;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.SearchUI
{
    public partial class GlobalSearchForm : Form
    {
        private readonly IClientRepository clientRepo;
        private readonly ILawyerRepository lawyerRepo;
        private readonly ICaseRepository caseRepo;

        public GlobalSearchForm()
        {
            InitializeComponent();
            clientRepo = ObjectHandler.GetClientRepository();
            lawyerRepo = ObjectHandler.GetLawyerRepository();
            caseRepo = ObjectHandler.GetCaseRepository();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Polish: Trim input before validation
            string keyword = txtSearch.Text.Trim();

            if (keyword.Length < 2)
            {
                MessageBox.Show("Please enter at least 2 characters to search.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSearch.Focus();
                return;
            }

            PerformSearch(keyword);
        }

        private void PerformSearch(string keyword)
        {
            // Polish: Cursor wait pattern and global try-catch
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            btnSearch.Enabled = false;
            txtSearch.Enabled = false;

            try
            {
                // 1. Search Clients
                var clients = clientRepo.SearchClients(keyword);
                dgvClients.Rows.Clear();
                foreach (var c in clients)
                {
                    dgvClients.Rows.Add(c.GetClientID(), c.GetName(), c.GetEmail(), c.GetPhone());
                }
                tabClients.Text = $"Clients ({clients.Count})";

                // 2. Search Lawyers
                var lawyers = lawyerRepo.SearchLawyers(keyword);
                dgvLawyers.Rows.Clear();
                foreach (var l in lawyers)
                {
                    dgvLawyers.Rows.Add(l.GetLawyerID(), l.GetName(), l.GetSpecialization(), l.GetEmail());
                }
                tabLawyers.Text = $"Lawyers ({lawyers.Count})";

                // 3. Search Cases
                var cases = caseRepo.SearchCases(keyword);
                dgvCases.Rows.Clear();
                foreach (var c in cases)
                {
                    dgvCases.Rows.Add(c.GetCaseID(), c.GetCaseNumber(), c.GetTitle(), c.GetStatus());
                }
                tabCases.Text = $"Cases ({cases.Count})";

                // Select the first tab that has results
                if (clients.Count > 0)
                    tabControlResults.SelectedTab = tabClients;
                else if (lawyers.Count > 0)
                    tabControlResults.SelectedTab = tabLawyers;
                else if (cases.Count > 0)
                    tabControlResults.SelectedTab = tabCases;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during search: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
                btnSearch.Enabled = true;
                txtSearch.Enabled = true;
                txtSearch.Focus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = Convert.ToInt32(dgvClients.Rows[e.RowIndex].Cells["colClientID"].Value);
                var client = clientRepo.GetClientByID(id);
                if (client != null)
                {
                    new AddEditClientForm(client).ShowDialog();
                    // Optional: re-run search to refresh
                    PerformSearch(txtSearch.Text.Trim());
                }
            }
        }

        private void dgvLawyers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = Convert.ToInt32(dgvLawyers.Rows[e.RowIndex].Cells["colLawyerID"].Value);
                var lawyer = lawyerRepo.GetLawyerByID(id);
                if (lawyer != null)
                {
                    new AddEditLawyerForm(lawyer).ShowDialog();
                    PerformSearch(txtSearch.Text.Trim());
                }
            }
        }

        private void dgvCases_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = Convert.ToInt32(dgvCases.Rows[e.RowIndex].Cells["colCaseID"].Value);
                var c = caseRepo.GetCaseByID(id);
                if (c != null)
                {
                    new AddEditCaseForm(c).ShowDialog();
                    PerformSearch(txtSearch.Text.Trim());
                }
            }
        }
    }
}
