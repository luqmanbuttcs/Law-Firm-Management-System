using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.CaseUI
{
    /// <summary>
    /// Displays a list of cases with status filtering, search, and role-based loading.
    /// Admin sees all cases; Lawyer sees assigned; Client sees own.
    /// </summary>
    public partial class CaseListForm : Form
    {
        private readonly ICaseRepository caseRepository;
        private readonly UserBL loggedInUser;
        private List<CaseBL> allCases;

        /// <summary>
        /// Initializes the CaseListForm with the logged-in user for role-based filtering.
        /// </summary>
        /// <param name="user">The currently logged-in user.</param>
        public CaseListForm(UserBL user)
        {
            InitializeComponent();
            caseRepository = ObjectHandler.GetCaseRepository();
            loggedInUser = user;
            allCases = new List<CaseBL>();
        }

        /// <summary>
        /// Loads cases on form open and selects "All" in the status filter.
        /// </summary>
        private void CaseListForm_Load(object sender, EventArgs e)
        {
            cmbStatusFilter.SelectedIndex = 0; // "All"
            LoadCases();
        }

        /// <summary>
        /// Fetches cases based on the logged-in user's role.
        /// </summary>
        private void LoadCases()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                string role = loggedInUser.GetRole();

                switch (role)
                {
                    case "Lawyer":
                        // Lawyer sees only assigned cases — need LawyerID
                        if (loggedInUser is LawyerBL lawyer)
                            allCases = caseRepository.GetCasesByLawyer(lawyer.GetLawyerID());
                        else
                            allCases = caseRepository.GetAllCases();
                        break;

                    case "Client":
                        // Client sees only own cases — need ClientID
                        if (loggedInUser is ClientBL client)
                            allCases = caseRepository.GetCasesByClient(client.GetClientID());
                        else
                            allCases = caseRepository.GetAllCases();
                        break;

                    default: // Admin, Receptionist
                        allCases = caseRepository.GetAllCases();
                        break;
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading cases: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        /// <summary>
        /// Applies both the status filter and search keyword to the loaded cases.
        /// </summary>
        private void ApplyFilters()
        {
            var filtered = allCases.AsEnumerable();

            // Status filter
            string statusFilter = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
            if (statusFilter != "All")
            {
                filtered = filtered.Where(c => c.GetStatus() == statusFilter);
            }

            // Keyword search
            string keyword = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(keyword))
            {
                filtered = filtered.Where(c =>
                    c.GetCaseNumber().ToLower().Contains(keyword) ||
                    c.GetTitle().ToLower().Contains(keyword) ||
                    c.GetClientName().ToLower().Contains(keyword) ||
                    c.GetLawyerName().ToLower().Contains(keyword));
            }

            BindGrid(filtered.ToList());
        }

        /// <summary>
        /// Binds cases to the DataGridView.
        /// </summary>
        private void BindGrid(List<CaseBL> cases)
        {
            dgvCases.Rows.Clear();
            foreach (var c in cases)
            {
                dgvCases.Rows.Add(
                    c.GetCaseID(),
                    c.GetCaseNumber(),
                    c.GetTitle(),
                    c.GetClientName(),
                    c.GetLawyerName(),
                    c.GetStatus(),
                    c.GetOpenedDate()
                );
            }
        }

        // ────────────────────────────────────────────
        // Event Handlers
        // ────────────────────────────────────────────

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnNewCase_Click(object sender, EventArgs e)
        {
            AddEditCaseForm addForm = new AddEditCaseForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadCases();
            }
        }

        private void btnViewEdit_Click(object sender, EventArgs e)
        {
            EditSelectedCase();
        }

        private void dgvCases_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditSelectedCase();
        }

        private void EditSelectedCase()
        {
            if (dgvCases.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a case.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int caseID = Convert.ToInt32(dgvCases.SelectedRows[0].Cells["colCaseID"].Value);
            
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            CaseBL caseToEdit = null;
            try
            {
                caseToEdit = caseRepository.GetCaseByID(caseID);
            }
            catch (Exception ex)
            {
                this.Cursor = originalCursor;
                MessageBox.Show("Error retrieving case: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.Cursor = originalCursor;

            if (caseToEdit != null)
            {
                AddEditCaseForm editForm = new AddEditCaseForm(caseToEdit);
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadCases();
            }
            else
            {
                MessageBox.Show("Case not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCloseCase_Click(object sender, EventArgs e)
        {
            if (dgvCases.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a case to close.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int caseID = Convert.ToInt32(dgvCases.SelectedRows[0].Cells["colCaseID"].Value);
            string caseNum = dgvCases.SelectedRows[0].Cells["colCaseNumber"].Value.ToString();
            string currentStatus = dgvCases.SelectedRows[0].Cells["colStatus"].Value.ToString();

            if (currentStatus == "Closed")
            {
                MessageBox.Show("This case is already closed.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to close case '{caseNum}'?",
                "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (caseRepository.CloseCase(caseID))
                    {
                        MessageBox.Show("Case closed successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCases();
                    }
                    else
                    {
                        MessageBox.Show("Failed to close case.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error closing case: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbStatusFilter.SelectedIndex = 0;
            LoadCases();
        }
    }
}
