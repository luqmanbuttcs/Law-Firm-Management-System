using System;
using System.Linq;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Forms.CaseUI;
using LawFirm.UI.Forms.DocumentUI;
using LawFirm.UI.Forms.HearingUI;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.LawyerUI
{
    public partial class LawyerDashboardForm : Form
    {
        private readonly ICaseRepository caseRepo;
        private readonly IHearingRepository hearingRepo;
        private readonly ILawyerRepository lawyerRepo;

        public LawyerDashboardForm()
        {
            InitializeComponent();
            caseRepo = ObjectHandler.GetCaseRepository();
            hearingRepo = ObjectHandler.GetHearingRepository();
            lawyerRepo = ObjectHandler.GetLawyerRepository();

            lblWelcome.Text = $"Welcome, {Session.CurrentUser.GetName()} (Lawyer)";
        }

        private void LawyerDashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                // We need the concrete LawyerBL to get the LawyerID (from UserID)
                if (!(Session.CurrentUser is LawyerBL lawyer))
                {
                    MessageBox.Show("Error resolving lawyer profile.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int lawyerID = lawyer.GetLawyerID();

                // Load My Cases (Open or In Progress)
                var myCases = caseRepo.GetCasesByLawyer(lawyerID)
                    .Where(c => c.GetStatus() == "Open" || c.GetStatus() == "In Progress")
                    .ToList();

                dgvMyCases.Rows.Clear();
                foreach (var c in myCases)
                {
                    dgvMyCases.Rows.Add(c.GetCaseID(), c.GetCaseNumber(), c.GetTitle(), c.GetStatus());
                }

                // Load Upcoming Hearings for these cases
                var allHearings = hearingRepo.GetUpcomingHearings();
                var myCaseNumbers = myCases.Select(c => c.GetCaseNumber()).ToHashSet();
                var myHearings = allHearings.Where(h => myCaseNumbers.Contains(h.GetCaseNumber())).Take(5);

                dgvUpcomingHearings.Rows.Clear();
                foreach (var h in myHearings)
                {
                    dgvUpcomingHearings.Rows.Add(h.GetCaseNumber(), h.GetHearingDate().ToString("g"), h.GetLocation());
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

        private void btnViewCase_Click(object sender, EventArgs e)
        {
            // For a lawyer, we just launch the CaseListForm in Lawyer view
            new CaseListForm(Session.CurrentUser).ShowDialog();
            LoadDashboardData();
        }

        private void btnUploadDoc_Click(object sender, EventArgs e)
        {
            if (dgvMyCases.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a case from 'My Cases' first to upload a document.");
                return;
            }

            int caseID = Convert.ToInt32(dgvMyCases.SelectedRows[0].Cells["colCaseID"].Value);
            string caseNum = dgvMyCases.SelectedRows[0].Cells["colCaseNumber"].Value.ToString();
            
            new DocumentListForm(caseID, caseNum, Session.GetCurrentUserID()).ShowDialog();
        }

        private void btnScheduleHearing_Click(object sender, EventArgs e)
        {
            if (dgvMyCases.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a case from 'My Cases' first to schedule a hearing.");
                return;
            }

            int caseID = Convert.ToInt32(dgvMyCases.SelectedRows[0].Cells["colCaseID"].Value);
            
            AddEditHearingForm form = new AddEditHearingForm(caseID);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadDashboardData();
            }
        }

        private void btnMyProfile_Click(object sender, EventArgs e)
        {
            if (Session.CurrentUser is LawyerBL lawyer)
            {
                new AddEditLawyerForm(lawyer).ShowDialog();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentUser = null;
            new SignInForm().Show();
            this.Close();
        }
    }
}
