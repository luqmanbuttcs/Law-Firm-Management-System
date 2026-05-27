using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.InvoiceUI
{
    /// <summary>
    /// Form for generating a new invoice. Automatically populates ClientName based on selected Case.
    /// </summary>
    public partial class GenerateInvoiceForm : Form
    {
        private readonly IInvoiceRepository invoiceRepository;
        private readonly ICaseRepository caseRepository;
        private List<CaseBL> casesList;

        public GenerateInvoiceForm()
        {
            InitializeComponent();
            invoiceRepository = ObjectHandler.GetInvoiceRepository();
            caseRepository = ObjectHandler.GetCaseRepository();

            dtpIssuedDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(30);

            LoadCases();
        }

        private void LoadCases()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                casesList = caseRepository.GetAllCases();
                cmbCase.Items.Clear();
                foreach (var c in casesList)
                {
                    cmbCase.Items.Add(c.GetCaseNumber() + " - " + c.GetTitle());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load cases: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        private void cmbCase_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCase.SelectedIndex >= 0)
            {
                // Auto-populate the client name text box based on selected case
                txtClientName.Text = casesList[cmbCase.SelectedIndex].GetClientName();
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                InvoiceBL inv = new InvoiceBL();
                inv.SetCaseID(casesList[cmbCase.SelectedIndex].GetCaseID());
                inv.SetClientID(casesList[cmbCase.SelectedIndex].GetClientID());
                inv.SetAmount(nudAmount.Value);
                inv.SetIssuedDate(dtpIssuedDate.Value.Date);
                inv.SetDueDate(dtpDueDate.Value.Date);
                inv.SetStatus("Unpaid");
                inv.SetNotes(txtNotes.Text.Trim());

                if (invoiceRepository.GenerateInvoice(inv))
                {
                    MessageBox.Show("Invoice generated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to generate invoice.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private bool ValidateInputs()
        {
            if (cmbCase.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a case.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCase.Focus();
                return false;
            }

            if (nudAmount.Value <= 0)
            {
                MessageBox.Show("Amount must be greater than zero.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudAmount.Focus();
                return false;
            }

            if (dtpDueDate.Value.Date < dtpIssuedDate.Value.Date)
            {
                MessageBox.Show("Due date cannot be earlier than issued date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDueDate.Focus();
                return false;
            }

            return true;
        }
    }
}
