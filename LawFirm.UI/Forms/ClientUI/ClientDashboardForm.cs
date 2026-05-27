using System;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.ClientUI
{
    public partial class ClientDashboardForm : Form
    {
        private readonly ICaseRepository caseRepo;
        private readonly IInvoiceRepository invoiceRepo;

        public ClientDashboardForm()
        {
            InitializeComponent();
            caseRepo = ObjectHandler.GetCaseRepository();
            invoiceRepo = ObjectHandler.GetInvoiceRepository();

            lblWelcome.Text = $"Welcome, {Session.CurrentUser.GetName()}";
        }

        private void ClientDashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                if (!(Session.CurrentUser is ClientBL client))
                {
                    MessageBox.Show("Error resolving client profile.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int clientID = client.GetClientID();

                // Load My Cases
                var myCases = caseRepo.GetCasesByClient(clientID);
                dgvMyCases.Rows.Clear();
                foreach (var c in myCases)
                {
                    dgvMyCases.Rows.Add(c.GetCaseNumber(), c.GetTitle(), c.GetLawyerName(), c.GetStatus());
                }

                // Load My Invoices
                var myInvoices = invoiceRepo.GetInvoicesByClient(clientID);
                dgvMyInvoices.Rows.Clear();
                foreach (var inv in myInvoices)
                {
                    dgvMyInvoices.Rows.Add(inv.GetCaseNumber(), inv.GetAmount(), inv.GetDueDate(), inv.GetStatus());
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

        private void btnMyProfile_Click(object sender, EventArgs e)
        {
            if (Session.CurrentUser is ClientBL client)
            {
                new AddEditClientForm(client).ShowDialog();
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
