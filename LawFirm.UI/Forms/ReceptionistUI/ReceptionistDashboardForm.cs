using System;
using System.Linq;
using System.Windows.Forms;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Forms.CaseUI;
using LawFirm.UI.Forms.ClientUI;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.ReceptionistUI
{
    public partial class ReceptionistDashboardForm : Form
    {
        private readonly IHearingRepository hearingRepo;

        public ReceptionistDashboardForm()
        {
            InitializeComponent();
            hearingRepo = ObjectHandler.GetHearingRepository();

            lblWelcome.Text = $"Welcome, {Session.CurrentUser.GetName()} (Receptionist)";
        }

        private void ReceptionistDashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                // Receptionist can see all upcoming hearings across the firm
                var allUpcomingHearings = hearingRepo.GetUpcomingHearings();

                dgvHearings.Rows.Clear();
                foreach (var h in allUpcomingHearings.Take(10)) // Show top 10 next hearings
                {
                    dgvHearings.Rows.Add(h.GetCaseNumber(), h.GetHearingDate().ToString("g"), h.GetLocation());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            // Launch AddClient form directly
            AddEditClientForm form = new AddEditClientForm();
            form.ShowDialog();
        }

        private void btnViewCases_Click(object sender, EventArgs e)
        {
            // Receptionist has view access (handled by CaseListForm internals checking Session)
            new CaseListForm(Session.CurrentUser).ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentUser = null;
            new SignInForm().Show();
            this.Close();
        }
    }
}
