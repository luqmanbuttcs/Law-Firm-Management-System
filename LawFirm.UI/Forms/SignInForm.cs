using System;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms
{
    /// <summary>
    /// Sign-in form for user authentication.
    /// Uses <see cref="IUserRepository"/> via <see cref="ObjectHandler"/>
    /// to verify credentials (DIP: depends on interface, not concrete class).
    /// </summary>
    public partial class SignInForm : Form
    {
        private readonly IUserRepository userRepository;

        /// <summary>
        /// Initializes the SignInForm and resolves the user repository.
        /// </summary>
        public SignInForm()
        {
            InitializeComponent();
            userRepository = ObjectHandler.GetUserRepository();
        }

        /// <summary>
        /// Handles the Sign In button click.
        /// Validates input, calls the repository, and routes to the correct dashboard.
        /// </summary>
        private void btnSignIn_Click(object sender, EventArgs e)
        {
            // ── Input validation ──
            if (Validations.IsNullOrEmpty(txtUsername.Text))
            {
                MessageBox.Show("Please enter your username.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (Validations.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please enter your password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                // ── Authentication ──
                // The sign-in constructor stores the plain password in PasswordHash field;
                // UserRepositoryDB.SignIn() will use BCrypt.Verify against the stored hash.
                UserBL credentials = new UserBL(txtUsername.Text.Trim(), txtPassword.Text);
                UserBL authenticatedUser = userRepository.SignIn(credentials);

                if (authenticatedUser == null)
                {
                    MessageBox.Show("Invalid username or password.", "Sign In Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // ── Route to dashboard based on role ──
                Session.CurrentUser = authenticatedUser;

                MessageBox.Show($"Welcome, {authenticatedUser.GetName()}!\nRole: {authenticatedUser.GetRole()}",
                    "Sign In Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                MainMenuForm.OpenDashboard(authenticatedUser);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error signing in: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        /// <summary>
        /// Opens the Sign Up form when the link label is clicked.
        /// </summary>
        private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            this.Hide();
            signUpForm.ShowDialog();
            this.Show();
        }
    }
}
