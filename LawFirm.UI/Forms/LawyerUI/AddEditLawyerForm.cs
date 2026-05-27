using System;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.LawyerUI
{
    /// <summary>
    /// Form for adding a new lawyer or editing an existing one.
    /// Validates input using <see cref="Validations"/> and delegates persistence
    /// to <see cref="ILawyerRepository"/> via <see cref="ObjectHandler"/>.
    /// </summary>
    public partial class AddEditLawyerForm : Form
    {
        private readonly ILawyerRepository lawyerRepository;
        private readonly IUserRepository userRepository;
        private readonly LawyerBL currentLawyer;
        private readonly bool isEditMode;

        /// <summary>
        /// Constructor for Add mode.
        /// </summary>
        public AddEditLawyerForm()
        {
            InitializeComponent();
            lawyerRepository = ObjectHandler.GetLawyerRepository();
            userRepository = ObjectHandler.GetUserRepository();
            isEditMode = false;
            lblTitle.Text = "Add New Lawyer";
        }

        /// <summary>
        /// Constructor for Edit mode.
        /// </summary>
        /// <param name="lawyer">The lawyer to edit.</param>
        public AddEditLawyerForm(LawyerBL lawyer)
        {
            InitializeComponent();
            lawyerRepository = ObjectHandler.GetLawyerRepository();
            userRepository = ObjectHandler.GetUserRepository();
            currentLawyer = lawyer;
            isEditMode = true;
            lblTitle.Text = "Edit Lawyer";

            PopulateFields();
            DisableAuthFieldsForEdit();
        }

        /// <summary>
        /// Fills form fields with existing lawyer data.
        /// </summary>
        private void PopulateFields()
        {
            if (currentLawyer != null)
            {
                txtName.Text = currentLawyer.GetName();
                txtUsername.Text = currentLawyer.GetUsername();
                txtEmail.Text = currentLawyer.GetEmail();
                txtPhone.Text = currentLawyer.GetPhone();
                txtCNIC.Text = currentLawyer.GetCNIC();
                txtSpecialization.Text = currentLawyer.GetSpecialization();
                txtBarNumber.Text = currentLawyer.GetBarNumber();
                nudHourlyRate.Value = currentLawyer.GetHourlyRate();
            }
        }

        /// <summary>
        /// Hides Username and Password fields in Edit mode.
        /// </summary>
        private void DisableAuthFieldsForEdit()
        {
            txtUsername.Enabled = false;
            txtPassword.Enabled = false;
            txtPassword.Text = "********";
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
                {
                    UpdateLawyer();
                }
                else
                {
                    AddNewLawyer();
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

        /// <summary>
        /// Handles the Cancel button click.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>
        /// Validates all input fields using the Validations utility class.
        /// </summary>
        private bool ValidateInputs()
        {
            // Name
            if (Validations.IsNullOrEmpty(txtName.Text.Trim()))
                return ShowError("Full Name is required.", txtName);

            // Email
            if (Validations.IsNullOrEmpty(txtEmail.Text.Trim()) || !Validations.IsValidEmail(txtEmail.Text.Trim()))
                return ShowError("A valid email address is required.", txtEmail);

            // Phone (optional but must be valid if provided)
            if (!Validations.IsNullOrEmpty(txtPhone.Text.Trim()) && !Validations.IsValidPhone(txtPhone.Text.Trim()))
                return ShowError("Phone must be 7–15 digits (optional leading +).", txtPhone);

            // CNIC (optional but must be valid if provided)
            if (!Validations.IsNullOrEmpty(txtCNIC.Text.Trim()) && !Validations.IsValidCNIC(txtCNIC.Text.Trim()))
                return ShowError("CNIC must follow XXXXX-XXXXXXX-X format.", txtCNIC);

            // Bar Number (required for lawyers)
            if (Validations.IsNullOrEmpty(txtBarNumber.Text.Trim()))
                return ShowError("Bar Number is required.", txtBarNumber);

            // Add-mode-only validations
            if (!isEditMode)
            {
                if (Validations.IsNullOrEmpty(txtUsername.Text.Trim()))
                    return ShowError("Username is required.", txtUsername);

                if (Validations.IsNullOrEmpty(txtPassword.Text) || !Validations.IsStrongPassword(txtPassword.Text))
                    return ShowError("Password must be 6–20 characters with at least one letter and one digit.", txtPassword);
            }

            return true;
        }

        /// <summary>
        /// Shows a validation error and focuses the offending control.
        /// </summary>
        private bool ShowError(string message, Control control)
        {
            MessageBox.Show(message, "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        /// <summary>
        /// Creates a new lawyer record via the repository.
        /// </summary>
        private void AddNewLawyer()
        {
            string username = txtUsername.Text.Trim();

            if (userRepository.UsernameExists(username))
            {
                ShowError("This username is already taken.", txtUsername);
                return;
            }

            LawyerBL newLawyer = new LawyerBL();
            newLawyer.SetName(txtName.Text.Trim());
            newLawyer.SetUsername(username);
            newLawyer.SetEmail(txtEmail.Text.Trim());
            newLawyer.SetPhone(txtPhone.Text.Trim());
            newLawyer.SetCNIC(txtCNIC.Text.Trim());
            newLawyer.SetSpecialization(txtSpecialization.Text.Trim());
            newLawyer.SetBarNumber(txtBarNumber.Text.Trim());
            newLawyer.SetHourlyRate(nudHourlyRate.Value);

            bool success = lawyerRepository.AddLawyer(newLawyer, txtPassword.Text);

            if (success)
            {
                MessageBox.Show("Lawyer added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Failed to add lawyer. The bar number may already exist.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates the existing lawyer record via the repository.
        /// </summary>
        private void UpdateLawyer()
        {
            currentLawyer.SetName(txtName.Text.Trim());
            currentLawyer.SetEmail(txtEmail.Text.Trim());
            currentLawyer.SetPhone(txtPhone.Text.Trim());
            currentLawyer.SetCNIC(txtCNIC.Text.Trim());
            currentLawyer.SetSpecialization(txtSpecialization.Text.Trim());
            currentLawyer.SetBarNumber(txtBarNumber.Text.Trim());
            currentLawyer.SetHourlyRate(nudHourlyRate.Value);

            bool success = lawyerRepository.UpdateLawyer(currentLawyer);

            if (success)
            {
                MessageBox.Show("Lawyer updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Failed to update lawyer.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
