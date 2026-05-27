using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.ClientUI
{
    /// <summary>
    /// Displays a list of active clients with search, add, edit, and deactivate functionality.
    /// </summary>
    public partial class ClientListForm : Form
    {
        private readonly IClientRepository clientRepository;
        private List<ClientBL> currentClients;

        /// <summary>
        /// Initializes the form and gets the client repository.
        /// </summary>
        public ClientListForm()
        {
            InitializeComponent();
            clientRepository = ObjectHandler.GetClientRepository();
            currentClients = new List<ClientBL>();
        }

        /// <summary>
        /// Loads clients when the form opens.
        /// </summary>
        private void ClientListForm_Load(object sender, EventArgs e)
        {
            LoadClients();
        }

        /// <summary>
        /// Fetches all active clients from the database and binds them to the grid.
        /// </summary>
        private void LoadClients()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                currentClients = clientRepository.GetAllActiveClients();
                BindGrid(currentClients);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading clients: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        /// <summary>
        /// Binds a list of clients to the DataGridView.
        /// </summary>
        private void BindGrid(List<ClientBL> clients)
        {
            dgvClients.Rows.Clear();
            foreach (var client in clients)
            {
                dgvClients.Rows.Add(
                    client.GetClientID(),
                    client.GetName(),
                    client.GetEmail(),
                    client.GetPhone(),
                    client.GetCNIC(),
                    client.GetAddress()
                );
            }
        }

        /// <summary>
        /// Filters the list based on the search box text.
        /// </summary>
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadClients();
            }
            else
            {
                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    currentClients = clientRepository.SearchClients(keyword);
                    BindGrid(currentClients);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching clients: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        /// <summary>
        /// Opens the AddEditClientForm in Add mode.
        /// </summary>
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            AddEditClientForm addForm = new AddEditClientForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadClients();
            }
        }

        /// <summary>
        /// Opens the AddEditClientForm in Edit mode for the selected client.
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedClient();
        }

        /// <summary>
        /// Double-clicking a row edits the client.
        /// </summary>
        private void dgvClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedClient();
            }
        }

        /// <summary>
        /// Helper to get the selected client ID and open the edit form.
        /// </summary>
        private void EditSelectedClient()
        {
            if (dgvClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a client to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int clientID = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["colClientID"].Value);
            
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            ClientBL clientToEdit = null;
            try
            {
                clientToEdit = clientRepository.GetClientByID(clientID);
            }
            catch (Exception ex)
            {
                this.Cursor = originalCursor;
                MessageBox.Show("Error retrieving client: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.Cursor = originalCursor;

            if (clientToEdit != null)
            {
                AddEditClientForm editForm = new AddEditClientForm(clientToEdit);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadClients();
                }
            }
            else
            {
                MessageBox.Show("Client not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Deactivates the selected client after confirmation.
        /// </summary>
        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a client to deactivate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int clientID = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["colClientID"].Value);
            string clientName = dgvClients.SelectedRows[0].Cells["colName"].Value.ToString();

            DialogResult result = MessageBox.Show($"Are you sure you want to deactivate client '{clientName}'?", 
                "Confirm Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (clientRepository.DeactivateClient(clientID))
                    {
                        MessageBox.Show("Client deactivated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadClients();
                    }
                    else
                    {
                        MessageBox.Show("Failed to deactivate client.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deactivating client: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        /// <summary>
        /// Refreshes the client list.
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadClients();
        }
    }
}
