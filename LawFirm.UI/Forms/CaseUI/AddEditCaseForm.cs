using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.CaseUI
{
    /// <summary>
    /// Form for creating a new case or editing an existing one.
    /// Populates Client and Lawyer ComboBoxes from their respective repositories.
    /// Auto-generates case number on Add mode.
    /// </summary>
    public partial class AddEditCaseForm : Form
    {
        private readonly ICaseRepository caseRepository;
        private readonly IClientRepository clientRepository;
        private readonly ILawyerRepository lawyerRepository;
        private readonly CaseBL currentCase;
        private readonly bool isEditMode;

        // Stores ComboBox data for ID lookup
        private List<ClientBL> clientList;
        private List<LawyerBL> lawyerList;

        /// <summary>
        /// Constructor for Add mode.
        /// </summary>
        public AddEditCaseForm()
        {
            InitializeComponent();
            caseRepository = ObjectHandler.GetCaseRepository();
            clientRepository = ObjectHandler.GetClientRepository();
            lawyerRepository = ObjectHandler.GetLawyerRepository();
            isEditMode = false;
            lblTitle.Text = "New Case";

            LoadDropdowns();
            GenerateCaseNumber();
            cmbStatus.SelectedIndex = 0; // "Open"
        }

        /// <summary>
        /// Constructor for Edit mode.
        /// </summary>
        /// <param name="existingCase">The case to edit.</param>
        public AddEditCaseForm(CaseBL existingCase)
        {
            InitializeComponent();
            caseRepository = ObjectHandler.GetCaseRepository();
            clientRepository = ObjectHandler.GetClientRepository();
            lawyerRepository = ObjectHandler.GetLawyerRepository();
            currentCase = existingCase;
            isEditMode = true;
            lblTitle.Text = "Edit Case";

            LoadDropdowns();
            PopulateFields();
        }

        /// <summary>
        /// Loads client and lawyer lists into ComboBoxes.
        /// </summary>
        private void LoadDropdowns()
        {
            // Load clients
            clientList = clientRepository.GetAllActiveClients();
            cmbClient.Items.Clear();
            foreach (var client in clientList)
            {
                cmbClient.Items.Add(client.GetName());
            }

            // Load lawyers (lightweight)
            lawyerList = lawyerRepository.GetAllLawyersForAssignment();
            cmbLawyer.Items.Clear();
            foreach (var lawyer in lawyerList)
            {
                cmbLawyer.Items.Add(lawyer.GetName());
            }
        }

        /// <summary>
        /// Auto-generates the next case number for Add mode.
        /// </summary>
        private void GenerateCaseNumber()
        {
            int year = DateTime.Now.Year;
            int nextSeq = caseRepository.GetNextCaseSequence(year);
            txtCaseNumber.Text = CaseBL.GenerateCaseNumber(nextSeq, year);
        }

        /// <summary>
        /// Populates form fields from the existing case (Edit mode).
        /// </summary>
        private void PopulateFields()
        {
            if (currentCase == null) return;

            txtCaseNumber.Text = currentCase.GetCaseNumber();
            txtCaseTitle.Text = currentCase.GetTitle();
            txtDescription.Text = currentCase.GetDescription();
            dtpOpenedDate.Value = currentCase.GetOpenedDate();

            // Select status
            for (int i = 0; i < cmbStatus.Items.Count; i++)
            {
                if (cmbStatus.Items[i].ToString() == currentCase.GetStatus())
                {
                    cmbStatus.SelectedIndex = i;
                    break;
                }
            }

            // Select client by matching ClientID
            for (int i = 0; i < clientList.Count; i++)
            {
                if (clientList[i].GetClientID() == currentCase.GetClientID())
                {
                    cmbClient.SelectedIndex = i;
                    break;
                }
            }

            // Select lawyer by matching LawyerID
            for (int i = 0; i < lawyerList.Count; i++)
            {
                if (lawyerList[i].GetLawyerID() == currentCase.GetLawyerID())
                {
                    cmbLawyer.SelectedIndex = i;
                    break;
                }
            }
        }

        /// <summary>
        /// Handles the Save button click.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                if (isEditMode)
                    UpdateCase();
                else
                    CreateNewCase();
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

        /// <summary>
        /// Handles the Cancel button click.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>
        /// Validates all inputs using the Validations utility class.
        /// </summary>
        private bool ValidateInputs()
        {
            if (Validations.IsNullOrEmpty(txtCaseTitle.Text.Trim()))
                return ShowError("Case title is required.", txtCaseTitle);

            if (cmbStatus.SelectedIndex < 0)
                return ShowError("Please select a status.", cmbStatus);

            if (cmbClient.SelectedIndex < 0)
                return ShowError("Please select a client.", cmbClient);

            if (cmbLawyer.SelectedIndex < 0)
                return ShowError("Please select a lawyer.", cmbLawyer);

            return true;
        }

        /// <summary>
        /// Shows a validation error and focuses the control.
        /// </summary>
        private bool ShowError(string message, Control control)
        {
            MessageBox.Show(message, "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        /// <summary>
        /// Creates a new case via the repository.
        /// </summary>
        private void CreateNewCase()
        {
            CaseBL newCase = new CaseBL();
            newCase.SetTitle(txtCaseTitle.Text.Trim());
            newCase.SetDescription(txtDescription.Text.Trim());
            newCase.SetStatus(cmbStatus.SelectedItem.ToString());
            newCase.SetOpenedDate(dtpOpenedDate.Value.Date);
            newCase.SetClientID(clientList[cmbClient.SelectedIndex].GetClientID());
            newCase.SetLawyerID(lawyerList[cmbLawyer.SelectedIndex].GetLawyerID());

            bool success = caseRepository.CreateCase(newCase);

            if (success)
            {
                MessageBox.Show("Case created successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Failed to create case.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates the existing case via the repository.
        /// </summary>
        private void UpdateCase()
        {
            // Update status
            string newStatus = cmbStatus.SelectedItem.ToString();
            bool statusOk = caseRepository.UpdateCaseStatus(currentCase.GetCaseID(), newStatus);

            // Reassign lawyer if changed
            int newLawyerID = lawyerList[cmbLawyer.SelectedIndex].GetLawyerID();
            bool lawyerOk = true;
            if (newLawyerID != currentCase.GetLawyerID())
            {
                lawyerOk = caseRepository.AssignLawyer(currentCase.GetCaseID(), newLawyerID);
            }

            if (statusOk && lawyerOk)
            {
                MessageBox.Show("Case updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Failed to update case.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
