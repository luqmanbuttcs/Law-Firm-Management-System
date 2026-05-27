using System;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms
{
    /// <summary>
    /// Sign-up form for new client registration.
    /// Validates all fields using <see cref="Validations"/> (SRP: validation logic
    /// is not in this form) and persists via <see cref="IUserRepository"/> (DIP).
    /// </summary>
    public partial class SignUpForm : Form
    {
        private readonly IUserRepository userRepository;

        /// <summary>
        /// Initializes the SignUpForm and resolves the user repository.
        /// </summary>
        public SignUpForm()
        {
            InitializeComponent();
            userRepository = ObjectHandler.GetUserRepository();

            // Pre-select "Client" as the only public sign-up role
            cmbRole.SelectedIndex = 0;
        }

        /// <summary>
        /// Handles the Sign Up button click.
        /// Validates every field, checks for duplicate username, then registers.
        /// </summary>
        private void btnSignUp_Click(object sender, EventArgs e)
        {
            // ── Field-by-field validation ──

            // Name
            if (Validations.IsNullOrEmpty(txtName.Text))
            {
                ShowError("Full Name is required.", txtName);
                return;
            }

            // Username
            if (Validations.IsNullOrEmpty(txtUsername.Text))
            {
                ShowError("Username is required.", txtUsername);
                return;
            }

            // Password
            if (Validations.IsNullOrEmpty(txtPassword.Text))
            {
                ShowError("Password is required.", txtPassword);
                return;
            }

            if (!Validations.IsStrongPassword(txtPassword.Text))
            {
                ShowError("Password must be 6–20 characters with at least one letter, one digit, and no spaces.",
                    txtPassword);
                return;
            }

            // Confirm Password
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ShowError("Passwords do not match.", txtConfirmPassword);
                return;
            }

            // Email
            if (Validations.IsNullOrEmpty(txtEmail.Text))
            {
                ShowError("Email is required.", txtEmail);
                return;
            }

            if (!Validations.IsValidEmail(txtEmail.Text))
            {
                ShowError("Please enter a valid email address (e.g., user@example.com).", txtEmail);
                return;
            }

            // Phone (optional but must be valid if provided)
            if (!Validations.IsNullOrEmpty(txtPhone.Text) && !Validations.IsValidPhone(txtPhone.Text))
            {
                ShowError("Please enter a valid phone number (7–15 digits, optional leading +).", txtPhone);
                return;
            }

            // CNIC (optional but must be valid if provided)
            if (!Validations.IsNullOrEmpty(txtCNIC.Text) && !Validations.IsValidCNIC(txtCNIC.Text))
            {
                ShowError("Please enter a valid CNIC (format: XXXXX-XXXXXXX-X).", txtCNIC);
                return;
            }

            // Role
            if (cmbRole.SelectedIndex < 0)
            {
                ShowError("Please select a role.", cmbRole);
                return;
            }

            // ── Check for duplicate username ──
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (userRepository.UsernameExists(txtUsername.Text.Trim()))
                {
                    this.Cursor = originalCursor;
                    ShowError("This username is already taken. Please choose another.", txtUsername);
                    return;
                }

                // ── Build the appropriate BL object ──
                string selectedRole = cmbRole.SelectedItem.ToString();
                UserBL newUser;

                switch (selectedRole)
                {
                    case "Client":
                        ClientBL client = new ClientBL();
                        client.SetName(txtName.Text.Trim());
                        client.SetUsername(txtUsername.Text.Trim());
                        client.SetEmail(txtEmail.Text.Trim());
                        client.SetPhone(txtPhone.Text.Trim());
                        client.SetCNIC(txtCNIC.Text.Trim());
                        newUser = client;
                        break;

                    default:
                        newUser = new UserBL();
                        newUser.SetName(txtName.Text.Trim());
                        newUser.SetUsername(txtUsername.Text.Trim());
                        newUser.SetEmail(txtEmail.Text.Trim());
                        newUser.SetPhone(txtPhone.Text.Trim());
                        newUser.SetCNIC(txtCNIC.Text.Trim());
                        newUser.SetRole(selectedRole);
                        break;
                }

                // ── Register the user ──
                bool success = userRepository.AddUser(newUser, txtPassword.Text);

                if (success)
                {
                    MessageBox.Show("Account created successfully! Please sign in.",
                        "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("An error occurred while creating your account. Please try again.",
                        "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        /// <summary>
        /// Returns to the Sign In form.
        /// </summary>
        private void lnkSignIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        // ────────────────────────────────────────────
        // Private Helpers
        // ────────────────────────────────────────────

        /// <summary>
        /// Shows a validation error message and focuses the offending control.
        /// </summary>
        /// <param name="message">The error message to display.</param>
        /// <param name="control">The control to focus after the message is dismissed.</param>
        private void ShowError(string message, Control control)
        {
            MessageBox.Show(message, "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }
    }
}
