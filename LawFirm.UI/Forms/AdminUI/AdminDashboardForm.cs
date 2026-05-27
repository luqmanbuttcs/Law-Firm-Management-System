using System;
using System.Linq;
using System.Windows.Forms;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Forms.CaseUI;
using LawFirm.UI.Forms.ClientUI;
using LawFirm.UI.Forms.InvoiceUI;
using LawFirm.UI.Forms.LawyerUI;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.AdminUI
{
    public partial class AdminDashboardForm : Form
    {
        private readonly IClientRepository clientRepo;
        private readonly ILawyerRepository lawyerRepo;
        private readonly ICaseRepository caseRepo;
        private readonly IInvoiceRepository invoiceRepo;

        public AdminDashboardForm()
        {
            InitializeComponent();
            clientRepo = ObjectHandler.GetClientRepository();
            lawyerRepo = ObjectHandler.GetLawyerRepository();
            caseRepo = ObjectHandler.GetCaseRepository();
            invoiceRepo = ObjectHandler.GetInvoiceRepository();

            lblWelcome.Text = $"Welcome, {Session.CurrentUser.GetName()} (Admin)";
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            LoadSummaryData();
        }

        private void LoadSummaryData()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                // Summary Cards
                lblTotalClients.Text = $"Total Clients\n{clientRepo.GetAllActiveClients().Count}";
                lblTotalLawyers.Text = $"Total Lawyers\n{lawyerRepo.GetAllActiveLawyers().Count}";
                
                var allCases = caseRepo.GetAllCases();
                lblOpenCases.Text = $"Open Cases\n{allCases.Count(c => c.GetStatus() == "Open" || c.GetStatus() == "In Progress")}";
                
                var unpaidInvoices = invoiceRepo.GetAllInvoices().Count(i => i.GetStatus() == "Unpaid" || i.GetStatus() == "Overdue");
                lblUnpaidInvoices.Text = $"Unpaid Invoices\n{unpaidInvoices}";

                // Recent Cases (Top 5)
                dgvRecentCases.Rows.Clear();
                foreach (var c in allCases.Take(5))
                {
                    dgvRecentCases.Rows.Add(c.GetCaseNumber(), c.GetTitle(), c.GetStatus());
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

        private void btnManageClients_Click(object sender, EventArgs e)
        {
            new ClientListForm().ShowDialog();
            LoadSummaryData();
        }

        private void btnManageLawyers_Click(object sender, EventArgs e)
        {
            new LawyerListForm().ShowDialog();
            LoadSummaryData();
        }

        private void btnManageCases_Click(object sender, EventArgs e)
        {
            new CaseListForm(Session.CurrentUser).ShowDialog();
            LoadSummaryData();
        }

        private void btnViewInvoices_Click(object sender, EventArgs e)
        {
            new InvoiceListForm(Session.CurrentUser).ShowDialog();
            LoadSummaryData();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentUser = null;
            new SignInForm().Show();
            this.Close();
        }
    }
}
