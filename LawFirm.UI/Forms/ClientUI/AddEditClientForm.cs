using System;
using System.Drawing;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.ClientUI
{
    /// <summary>
    /// Form for adding a new client or editing an existing one.
    /// Validates input using <see cref="Validations"/> and delegates persistence
    /// to <see cref="IClientRepository"/> and <see cref="IUserRepository"/>.
    /// </summary>
    public partial class AddEditClientForm : Form
    {
        private readonly IClientRepository clientRepository;
        private readonly IUserRepository userRepository;
        private readonly ClientBL currentClient;
        private readonly bool isEditMode;

        /// <summary>
        /// Constructor for Add mode.
        /// </summary>
        public AddEditClientForm()
        {
            InitializeComponent();
            clientRepository = ObjectHandler.GetClientRepository();
            userRepository = ObjectHandler.GetUserRepository();
            isEditMode = false;
            lblTitle.Text = "Add New Client";
        }

        /// <summary>
        /// Constructor for Edit mode.
        /// </summary>
        /// <param name="client">The client to edit.</param>
        public AddEditClientForm(ClientBL client)
        {
            InitializeComponent();
            clientRepository = ObjectHandler.GetClientRepository();
            userRepository = ObjectHandler.GetUserRepository();
            currentClient = client;
            isEditMode = true;
            lblTitle.Text = "Edit Client";

            PopulateFields();
            DisableAuthFieldsForEdit();
        }

        /// <summary>
        /// Fills form fields with existing client data.
        /// </summary>
        private void PopulateFields()
        {
            if (currentClient != null)
            {
                txtName.Text = currentClient.GetName();
                txtUsername.Text = currentClient.GetUsername();
                txtEmail.Text = currentClient.GetEmail();
                txtPhone.Text = currentClient.GetPhone();
                txtCNIC.Text = currentClient.GetCNIC();
                txtAddress.Text = currentClient.GetAddress();
                txtNotes.Text = currentClient.GetNotes();
            }
        }

        /// <summary>
        /// Hides Username and Password in Edit mode.
        /// </summary>
        private void DisableAuthFieldsForEdit()
        {
            txtUsername.Enabled = false;
            txtPassword.Enabled = false;
            txtPassword.Text = "********";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                if (isEditMode)
                {
                    UpdateClient();
                }
                else
                {
                    AddNewClient();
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
            if (Validations.IsNullOrEmpty(txtName.Text.Trim())) return ShowError("Name is required.", txtName);
            if (Validations.IsNullOrEmpty(txtEmail.Text.Trim()) || !Validations.IsValidEmail(txtEmail.Text.Trim()))
                return ShowError("Valid email is required.", txtEmail);

            if (!Validations.IsNullOrEmpty(txtPhone.Text.Trim()) && !Validations.IsValidPhone(txtPhone.Text.Trim()))
                return ShowError("Phone must be 7-15 digits.", txtPhone);

            if (!Validations.IsNullOrEmpty(txtCNIC.Text.Trim()) && !Validations.IsValidCNIC(txtCNIC.Text.Trim()))
                return ShowError("CNIC must follow XXXXX-XXXXXXX-X format.", txtCNIC);

            if (!isEditMode)
            {
                if (Validations.IsNullOrEmpty(txtUsername.Text.Trim())) return ShowError("Username is required.", txtUsername);
                if (Validations.IsNullOrEmpty(txtPassword.Text) || !Validations.IsStrongPassword(txtPassword.Text))
                    return ShowError("Password must be 6-20 characters with at least one letter and digit.", txtPassword);
            }

            return true;
        }

        private bool ShowError(string message, Control control)
        {
            MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        private void AddNewClient()
        {
            string username = txtUsername.Text.Trim();
            if (userRepository.UsernameExists(username))
            {
                ShowError("Username is already taken.", txtUsername);
                return;
            }

            ClientBL newClient = new ClientBL();
            newClient.SetName(txtName.Text.Trim());
            newClient.SetUsername(username);
            newClient.SetEmail(txtEmail.Text.Trim());
            newClient.SetPhone(txtPhone.Text.Trim());
            newClient.SetCNIC(txtCNIC.Text.Trim());
            newClient.SetAddress(txtAddress.Text.Trim());
            newClient.SetNotes(txtNotes.Text.Trim());
            
            bool success = clientRepository.AddClient(newClient, txtPassword.Text);

            if (success)
            {
                MessageBox.Show("Client added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Failed to add client.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateClient()
        {
            currentClient.SetName(txtName.Text.Trim());
            currentClient.SetEmail(txtEmail.Text.Trim());
            currentClient.SetPhone(txtPhone.Text.Trim());
            currentClient.SetCNIC(txtCNIC.Text.Trim());
            currentClient.SetAddress(txtAddress.Text.Trim());
            currentClient.SetNotes(txtNotes.Text.Trim());

            bool success = clientRepository.UpdateClient(currentClient);

            if (success)
            {
                MessageBox.Show("Client updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Failed to update client.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
