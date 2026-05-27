namespace LawFirm.UI.Forms.SearchUI
{
    partial class GlobalSearchForm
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
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.tabControlResults = new System.Windows.Forms.TabControl();
            this.tabClients = new System.Windows.Forms.TabPage();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.colClientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClientEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClientPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabLawyers = new System.Windows.Forms.TabPage();
            this.dgvLawyers = new System.Windows.Forms.DataGridView();
            this.colLawyerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLawyerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLawyerSpecialization = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLawyerEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabCases = new System.Windows.Forms.TabPage();
            this.dgvCases = new System.Windows.Forms.DataGridView();
            this.colCaseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCaseNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCaseTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCaseStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.pnlTop.SuspendLayout();
            this.tabControlResults.SuspendLayout();
            this.tabClients.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            this.tabLawyers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLawyers)).BeginInit();
            this.tabCases.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCases)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(25, 25, 112);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Controls.Add(this.lblSearch);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(900, 80);
            this.pnlTop.TabIndex = 0;
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Global Search";
            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSearch.ForeColor = System.Drawing.Color.White;
            this.lblSearch.Location = new System.Drawing.Point(260, 28);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(68, 20);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Keyword:";
            // txtSearch
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSearch.Location = new System.Drawing.Point(340, 25);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(400, 27);
            this.txtSearch.TabIndex = 2;
            this.toolTip1.SetToolTip(this.txtSearch, "Enter at least 2 characters to search across clients, lawyers, and cases.");
            // btnSearch
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(30, 144, 255);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(760, 23);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 32);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.toolTip1.SetToolTip(this.btnSearch, "Execute the global search.");
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // tabControlResults
            this.tabControlResults.Controls.Add(this.tabClients);
            this.tabControlResults.Controls.Add(this.tabLawyers);
            this.tabControlResults.Controls.Add(this.tabCases);
            this.tabControlResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlResults.Location = new System.Drawing.Point(0, 80);
            this.tabControlResults.Name = "tabControlResults";
            this.tabControlResults.SelectedIndex = 0;
            this.tabControlResults.Size = new System.Drawing.Size(900, 420);
            this.tabControlResults.TabIndex = 1;
            // tabClients
            this.tabClients.Controls.Add(this.dgvClients);
            this.tabClients.Location = new System.Drawing.Point(4, 26);
            this.tabClients.Name = "tabClients";
            this.tabClients.Padding = new System.Windows.Forms.Padding(3);
            this.tabClients.Size = new System.Drawing.Size(892, 390);
            this.tabClients.TabIndex = 0;
            this.tabClients.Text = "Clients";
            this.tabClients.UseVisualStyleBackColor = true;
            // dgvClients
            this.dgvClients.AllowUserToAddRows = false;
            this.dgvClients.AllowUserToDeleteRows = false;
            this.dgvClients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClients.BackgroundColor = System.Drawing.Color.White;
            this.dgvClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colClientID,
            this.colClientName,
            this.colClientEmail,
            this.colClientPhone});
            this.dgvClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClients.Location = new System.Drawing.Point(3, 3);
            this.dgvClients.MultiSelect = false;
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.ReadOnly = true;
            this.dgvClients.RowHeadersVisible = false;
            this.dgvClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClients.Size = new System.Drawing.Size(886, 384);
            this.dgvClients.TabIndex = 0;
            this.toolTip1.SetToolTip(this.dgvClients, "Double-click a row to open client details.");
            this.dgvClients.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClients_CellDoubleClick);
            // colClientID
            this.colClientID.HeaderText = "ID";
            this.colClientID.Name = "colClientID";
            this.colClientID.ReadOnly = true;
            this.colClientID.Visible = false;
            // colClientName
            this.colClientName.HeaderText = "Name";
            this.colClientName.Name = "colClientName";
            this.colClientName.ReadOnly = true;
            // colClientEmail
            this.colClientEmail.HeaderText = "Email";
            this.colClientEmail.Name = "colClientEmail";
            this.colClientEmail.ReadOnly = true;
            // colClientPhone
            this.colClientPhone.HeaderText = "Phone";
            this.colClientPhone.Name = "colClientPhone";
            this.colClientPhone.ReadOnly = true;
            // tabLawyers
            this.tabLawyers.Controls.Add(this.dgvLawyers);
            this.tabLawyers.Location = new System.Drawing.Point(4, 26);
            this.tabLawyers.Name = "tabLawyers";
            this.tabLawyers.Padding = new System.Windows.Forms.Padding(3);
            this.tabLawyers.Size = new System.Drawing.Size(892, 390);
            this.tabLawyers.TabIndex = 1;
            this.tabLawyers.Text = "Lawyers";
            this.tabLawyers.UseVisualStyleBackColor = true;
            // dgvLawyers
            this.dgvLawyers.AllowUserToAddRows = false;
            this.dgvLawyers.AllowUserToDeleteRows = false;
            this.dgvLawyers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLawyers.BackgroundColor = System.Drawing.Color.White;
            this.dgvLawyers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLawyers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLawyerID,
            this.colLawyerName,
            this.colLawyerSpecialization,
            this.colLawyerEmail});
            this.dgvLawyers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLawyers.Location = new System.Drawing.Point(3, 3);
            this.dgvLawyers.MultiSelect = false;
            this.dgvLawyers.Name = "dgvLawyers";
            this.dgvLawyers.ReadOnly = true;
            this.dgvLawyers.RowHeadersVisible = false;
            this.dgvLawyers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLawyers.Size = new System.Drawing.Size(886, 384);
            this.dgvLawyers.TabIndex = 0;
            this.toolTip1.SetToolTip(this.dgvLawyers, "Double-click a row to open lawyer details.");
            this.dgvLawyers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLawyers_CellDoubleClick);
            // colLawyerID
            this.colLawyerID.HeaderText = "ID";
            this.colLawyerID.Name = "colLawyerID";
            this.colLawyerID.ReadOnly = true;
            this.colLawyerID.Visible = false;
            // colLawyerName
            this.colLawyerName.HeaderText = "Name";
            this.colLawyerName.Name = "colLawyerName";
            this.colLawyerName.ReadOnly = true;
            // colLawyerSpecialization
            this.colLawyerSpecialization.HeaderText = "Specialization";
            this.colLawyerSpecialization.Name = "colLawyerSpecialization";
            this.colLawyerSpecialization.ReadOnly = true;
            // colLawyerEmail
            this.colLawyerEmail.HeaderText = "Email";
            this.colLawyerEmail.Name = "colLawyerEmail";
            this.colLawyerEmail.ReadOnly = true;
            // tabCases
            this.tabCases.Controls.Add(this.dgvCases);
            this.tabCases.Location = new System.Drawing.Point(4, 26);
            this.tabCases.Name = "tabCases";
            this.tabCases.Padding = new System.Windows.Forms.Padding(3);
            this.tabCases.Size = new System.Drawing.Size(892, 390);
            this.tabCases.TabIndex = 2;
            this.tabCases.Text = "Cases";
            this.tabCases.UseVisualStyleBackColor = true;
            // dgvCases
            this.dgvCases.AllowUserToAddRows = false;
            this.dgvCases.AllowUserToDeleteRows = false;
            this.dgvCases.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCases.BackgroundColor = System.Drawing.Color.White;
            this.dgvCases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCases.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCaseID,
            this.colCaseNumber,
            this.colCaseTitle,
            this.colCaseStatus});
            this.dgvCases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCases.Location = new System.Drawing.Point(3, 3);
            this.dgvCases.MultiSelect = false;
            this.dgvCases.Name = "dgvCases";
            this.dgvCases.ReadOnly = true;
            this.dgvCases.RowHeadersVisible = false;
            this.dgvCases.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCases.Size = new System.Drawing.Size(886, 384);
            this.dgvCases.TabIndex = 0;
            this.toolTip1.SetToolTip(this.dgvCases, "Double-click a row to open case details.");
            this.dgvCases.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCases_CellDoubleClick);
            // colCaseID
            this.colCaseID.HeaderText = "ID";
            this.colCaseID.Name = "colCaseID";
            this.colCaseID.ReadOnly = true;
            this.colCaseID.Visible = false;
            // colCaseNumber
            this.colCaseNumber.HeaderText = "Case Number";
            this.colCaseNumber.Name = "colCaseNumber";
            this.colCaseNumber.ReadOnly = true;
            // colCaseTitle
            this.colCaseTitle.HeaderText = "Title";
            this.colCaseTitle.Name = "colCaseTitle";
            this.colCaseTitle.ReadOnly = true;
            // colCaseStatus
            this.colCaseStatus.HeaderText = "Status";
            this.colCaseStatus.Name = "colCaseStatus";
            this.colCaseStatus.ReadOnly = true;
            // pnlBottom
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 500);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(900, 50);
            this.pnlBottom.TabIndex = 2;
            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(780, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.toolTip1.SetToolTip(this.btnClose, "Close search window.");
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // GlobalSearchForm
            this.AcceptButton = this.btnSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.tabControlResults);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "GlobalSearchForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Global Search";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tabControlResults.ResumeLayout(false);
            this.tabClients.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.tabLawyers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLawyers)).EndInit();
            this.tabCases.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCases)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TabControl tabControlResults;
        private System.Windows.Forms.TabPage tabClients;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClientName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClientEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClientPhone;
        private System.Windows.Forms.TabPage tabLawyers;
        private System.Windows.Forms.DataGridView dgvLawyers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLawyerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLawyerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLawyerSpecialization;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLawyerEmail;
        private System.Windows.Forms.TabPage tabCases;
        private System.Windows.Forms.DataGridView dgvCases;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaseID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaseNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaseTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaseStatus;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
