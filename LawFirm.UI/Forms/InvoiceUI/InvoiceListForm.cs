using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.InvoiceUI
{
    /// <summary>
    /// Displays a list of invoices. Role-based loading: Admin sees all,
    /// Client sees only their own. Highlights overdue invoices in pink.
    /// </summary>
    public partial class InvoiceListForm : Form
    {
        private readonly IInvoiceRepository invoiceRepository;
        private readonly UserBL loggedInUser;
        private List<InvoiceBL> allInvoices;

        /// <summary>
        /// Constructor accepting the logged-in user for role-based loading.
        /// </summary>
        public InvoiceListForm(UserBL user)
        {
            InitializeComponent();
            invoiceRepository = ObjectHandler.GetInvoiceRepository();
            loggedInUser = user;
            allInvoices = new List<InvoiceBL>();

            // Hide CRUD buttons if Client
            if (loggedInUser.GetRole() == "Client")
            {
                btnGenerate.Visible = false;
                btnMarkPaid.Visible = false;
                btnCancel.Visible = false;
            }
        }

        private void InvoiceListForm_Load(object sender, EventArgs e)
        {
            cmbStatusFilter.SelectedIndex = 0; // "All"
            LoadInvoices();
        }

        private void LoadInvoices()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (loggedInUser.GetRole() == "Client" && loggedInUser is ClientBL client)
                {
                    allInvoices = invoiceRepository.GetInvoicesByClient(client.GetClientID());
                }
                else
                {
                    allInvoices = invoiceRepository.GetAllInvoices();
                }

                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading invoices: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        private void ApplyFilter()
        {
            string filter = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
            var filtered = allInvoices.AsEnumerable();

            if (filter != "All")
            {
                if (filter == "Overdue")
                {
                    // Use domain logic
                    filtered = filtered.Where(i => i.IsOverdue());
                }
                else
                {
                    filtered = filtered.Where(i => i.GetStatus() == filter);
                }
            }

            BindGrid(filtered.ToList());
        }

        private void BindGrid(List<InvoiceBL> invoices)
        {
            dgvInvoices.Rows.Clear();
            foreach (var inv in invoices)
            {
                dgvInvoices.Rows.Add(
                    inv.GetInvoiceID(),
                    inv.GetCaseNumber(),
                    inv.GetClientName(),
                    inv.GetAmount(),
                    inv.GetIssuedDate(),
                    inv.GetDueDate(),
                    inv.GetStatus()
                );
            }
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        /// <summary>
        /// Highlights overdue rows in light pink during paint event.
        /// </summary>
        private void dgvInvoices_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string status = dgvInvoices.Rows[e.RowIndex].Cells["colStatus"].Value?.ToString();
                DateTime dueDate = Convert.ToDateTime(dgvInvoices.Rows[e.RowIndex].Cells["colDueDate"].Value);

                if ((status == "Unpaid" || status == "Overdue") && dueDate < DateTime.Today)
                {
                    dgvInvoices.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightPink;
                    dgvInvoices.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.HotPink;
                }
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateInvoiceForm form = new GenerateInvoiceForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadInvoices();
        }

        private void btnMarkPaid_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an invoice.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["colInvoiceID"].Value);
            string currentStatus = dgvInvoices.SelectedRows[0].Cells["colStatus"].Value.ToString();

            if (currentStatus == "Paid")
            {
                MessageBox.Show("Invoice is already paid.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Mark this invoice as Paid?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (invoiceRepository.MarkAsPaid(id))
                    {
                        MessageBox.Show("Invoice marked as paid.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadInvoices();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update invoice.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error marking invoice as paid: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an invoice.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["colInvoiceID"].Value);
            string currentStatus = dgvInvoices.SelectedRows[0].Cells["colStatus"].Value.ToString();

            if (currentStatus == "Paid" || currentStatus == "Cancelled")
            {
                MessageBox.Show($"Cannot cancel a '{currentStatus}' invoice.", "Invalid Operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to cancel this invoice?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (invoiceRepository.CancelInvoice(id))
                    {
                        MessageBox.Show("Invoice cancelled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadInvoices();
                    }
                    else
                    {
                        MessageBox.Show("Failed to cancel invoice.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error cancelling invoice: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            cmbStatusFilter.SelectedIndex = 0;
            LoadInvoices();
        }
    }
}
