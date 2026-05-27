namespace LawFirm.UI.Forms.AdminUI
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.lblUnpaidInvoices = new System.Windows.Forms.Label();
            this.lblOpenCases = new System.Windows.Forms.Label();
            this.lblTotalLawyers = new System.Windows.Forms.Label();
            this.lblTotalClients = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnManageClients = new System.Windows.Forms.Button();
            this.btnManageLawyers = new System.Windows.Forms.Button();
            this.btnManageCases = new System.Windows.Forms.Button();
            this.btnViewInvoices = new System.Windows.Forms.Button();
            this.lblRecentCases = new System.Windows.Forms.Label();
            this.dgvRecentCases = new System.Windows.Forms.DataGridView();
            this.colCaseNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTop.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentCases)).BeginInit();
            this.SuspendLayout();
            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(25, 25, 112);
            this.pnlTop.Controls.Add(this.lblWelcome);
            this.pnlTop.Controls.Add(this.btnLogout);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(900, 70);
            this.pnlTop.TabIndex = 0;
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Admin Dashboard";
            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(770, 18);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 35);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Logout";
            this.toolTip1.SetToolTip(this.btnLogout, "Log out of the system.");
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // lblWelcome
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(500, 25);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(250, 25);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "Welcome, Admin";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // pnlCards
            this.pnlCards.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pnlCards.Controls.Add(this.lblUnpaidInvoices);
            this.pnlCards.Controls.Add(this.lblOpenCases);
            this.pnlCards.Controls.Add(this.lblTotalLawyers);
            this.pnlCards.Controls.Add(this.lblTotalClients);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Location = new System.Drawing.Point(0, 70);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Size = new System.Drawing.Size(900, 100);
            this.pnlCards.TabIndex = 1;
            // lblTotalClients
            this.lblTotalClients.BackColor = System.Drawing.Color.White;
            this.lblTotalClients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalClients.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalClients.Location = new System.Drawing.Point(20, 15);
            this.lblTotalClients.Name = "lblTotalClients";
            this.lblTotalClients.Size = new System.Drawing.Size(190, 70);
            this.lblTotalClients.TabIndex = 0;
            this.lblTotalClients.Text = "Total Clients\n0";
            this.lblTotalClients.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblTotalLawyers
            this.lblTotalLawyers.BackColor = System.Drawing.Color.White;
            this.lblTotalLawyers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalLawyers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalLawyers.Location = new System.Drawing.Point(230, 15);
            this.lblTotalLawyers.Name = "lblTotalLawyers";
            this.lblTotalLawyers.Size = new System.Drawing.Size(190, 70);
            this.lblTotalLawyers.TabIndex = 1;
            this.lblTotalLawyers.Text = "Total Lawyers\n0";
            this.lblTotalLawyers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblOpenCases
            this.lblOpenCases.BackColor = System.Drawing.Color.White;
            this.lblOpenCases.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOpenCases.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOpenCases.Location = new System.Drawing.Point(440, 15);
            this.lblOpenCases.Name = "lblOpenCases";
            this.lblOpenCases.Size = new System.Drawing.Size(190, 70);
            this.lblOpenCases.TabIndex = 2;
            this.lblOpenCases.Text = "Open Cases\n0";
            this.lblOpenCases.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblUnpaidInvoices
            this.lblUnpaidInvoices.BackColor = System.Drawing.Color.White;
            this.lblUnpaidInvoices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblUnpaidInvoices.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUnpaidInvoices.Location = new System.Drawing.Point(650, 15);
            this.lblUnpaidInvoices.Name = "lblUnpaidInvoices";
            this.lblUnpaidInvoices.Size = new System.Drawing.Size(190, 70);
            this.lblUnpaidInvoices.TabIndex = 3;
            this.lblUnpaidInvoices.Text = "Unpaid Invoices\n0";
            this.lblUnpaidInvoices.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // pnlButtons
            this.pnlButtons.Controls.Add(this.btnManageClients);
            this.pnlButtons.Controls.Add(this.btnManageLawyers);
            this.pnlButtons.Controls.Add(this.btnManageCases);
            this.pnlButtons.Controls.Add(this.btnViewInvoices);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 170);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(900, 60);
            this.pnlButtons.TabIndex = 2;
            // btnManageClients
            this.btnManageClients.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnManageClients.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageClients.FlatAppearance.BorderSize = 0;
            this.btnManageClients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageClients.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnManageClients.ForeColor = System.Drawing.Color.White;
            this.btnManageClients.Location = new System.Drawing.Point(20, 10);
            this.btnManageClients.Name = "btnManageClients";
            this.btnManageClients.Size = new System.Drawing.Size(150, 40);
            this.btnManageClients.TabIndex = 0;
            this.btnManageClients.Text = "Manage Clients";
            this.toolTip1.SetToolTip(this.btnManageClients, "Open the Client Management module.");
            this.btnManageClients.UseVisualStyleBackColor = false;
            this.btnManageClients.Click += new System.EventHandler(this.btnManageClients_Click);
            // btnManageLawyers
            this.btnManageLawyers.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnManageLawyers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageLawyers.FlatAppearance.BorderSize = 0;
            this.btnManageLawyers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageLawyers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnManageLawyers.ForeColor = System.Drawing.Color.White;
            this.btnManageLawyers.Location = new System.Drawing.Point(180, 10);
            this.btnManageLawyers.Name = "btnManageLawyers";
            this.btnManageLawyers.Size = new System.Drawing.Size(150, 40);
            this.btnManageLawyers.TabIndex = 1;
            this.btnManageLawyers.Text = "Manage Lawyers";
            this.toolTip1.SetToolTip(this.btnManageLawyers, "Open the Lawyer Management module.");
            this.btnManageLawyers.UseVisualStyleBackColor = false;
            this.btnManageLawyers.Click += new System.EventHandler(this.btnManageLawyers_Click);
            // btnManageCases
            this.btnManageCases.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnManageCases.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageCases.FlatAppearance.BorderSize = 0;
            this.btnManageCases.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageCases.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnManageCases.ForeColor = System.Drawing.Color.White;
            this.btnManageCases.Location = new System.Drawing.Point(340, 10);
            this.btnManageCases.Name = "btnManageCases";
            this.btnManageCases.Size = new System.Drawing.Size(150, 40);
            this.btnManageCases.TabIndex = 2;
            this.btnManageCases.Text = "Manage Cases";
            this.toolTip1.SetToolTip(this.btnManageCases, "Open the Case Management module.");
            this.btnManageCases.UseVisualStyleBackColor = false;
            this.btnManageCases.Click += new System.EventHandler(this.btnManageCases_Click);
            // btnViewInvoices
            this.btnViewInvoices.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnViewInvoices.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewInvoices.FlatAppearance.BorderSize = 0;
            this.btnViewInvoices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewInvoices.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewInvoices.ForeColor = System.Drawing.Color.White;
            this.btnViewInvoices.Location = new System.Drawing.Point(500, 10);
            this.btnViewInvoices.Name = "btnViewInvoices";
            this.btnViewInvoices.Size = new System.Drawing.Size(150, 40);
            this.btnViewInvoices.TabIndex = 3;
            this.btnViewInvoices.Text = "View Invoices";
            this.toolTip1.SetToolTip(this.btnViewInvoices, "Open the Financial / Invoice module.");
            this.btnViewInvoices.UseVisualStyleBackColor = false;
            this.btnViewInvoices.Click += new System.EventHandler(this.btnViewInvoices_Click);
            // lblRecentCases
            this.lblRecentCases.AutoSize = true;
            this.lblRecentCases.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRecentCases.Location = new System.Drawing.Point(16, 245);
            this.lblRecentCases.Name = "lblRecentCases";
            this.lblRecentCases.Size = new System.Drawing.Size(109, 21);
            this.lblRecentCases.TabIndex = 3;
            this.lblRecentCases.Text = "Recent Cases";
            // dgvRecentCases
            this.dgvRecentCases.AllowUserToAddRows = false;
            this.dgvRecentCases.AllowUserToDeleteRows = false;
            this.dgvRecentCases.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentCases.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentCases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentCases.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCaseNumber,
            this.colTitle,
            this.colStatus});
            this.dgvRecentCases.Location = new System.Drawing.Point(20, 275);
            this.dgvRecentCases.Name = "dgvRecentCases";
            this.dgvRecentCases.ReadOnly = true;
            this.dgvRecentCases.RowHeadersVisible = false;
            this.dgvRecentCases.Size = new System.Drawing.Size(850, 150);
            this.dgvRecentCases.TabIndex = 4;
            // colCaseNumber
            this.colCaseNumber.HeaderText = "Case Number";
            this.colCaseNumber.Name = "colCaseNumber";
            this.colCaseNumber.ReadOnly = true;
            // colTitle
            this.colTitle.HeaderText = "Title";
            this.colTitle.Name = "colTitle";
            this.colTitle.ReadOnly = true;
            // colStatus
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // AdminDashboardForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnLogout;
            this.ClientSize = new System.Drawing.Size(900, 450);
            this.Controls.Add(this.dgvRecentCases);
            this.Controls.Add(this.lblRecentCases);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlCards.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentCases)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
        }
        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Label lblTotalClients;
        private System.Windows.Forms.Label lblTotalLawyers;
        private System.Windows.Forms.Label lblOpenCases;
        private System.Windows.Forms.Label lblUnpaidInvoices;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnManageClients;
        private System.Windows.Forms.Button btnManageLawyers;
        private System.Windows.Forms.Button btnManageCases;
        private System.Windows.Forms.Button btnViewInvoices;
        private System.Windows.Forms.Label lblRecentCases;
        private System.Windows.Forms.DataGridView dgvRecentCases;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaseNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
