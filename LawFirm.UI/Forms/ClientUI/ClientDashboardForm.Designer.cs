namespace LawFirm.UI.Forms.ClientUI
{
    partial class ClientDashboardForm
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnMyProfile = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lblMyCases = new System.Windows.Forms.Label();
            this.dgvMyCases = new System.Windows.Forms.DataGridView();
            this.colCaseNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLawyer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblMyInvoices = new System.Windows.Forms.Label();
            this.dgvMyInvoices = new System.Windows.Forms.DataGridView();
            this.colInvoiceCase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInvStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTop.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyCases)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyInvoices)).BeginInit();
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
            this.lblTitle.Text = "Client Portal";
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
            this.lblWelcome.Text = "Welcome, Client";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // pnlButtons
            this.pnlButtons.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pnlButtons.Controls.Add(this.btnMyProfile);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 70);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(900, 60);
            this.pnlButtons.TabIndex = 1;
            // btnMyProfile
            this.btnMyProfile.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnMyProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMyProfile.FlatAppearance.BorderSize = 0;
            this.btnMyProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyProfile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMyProfile.ForeColor = System.Drawing.Color.White;
            this.btnMyProfile.Location = new System.Drawing.Point(20, 10);
            this.btnMyProfile.Name = "btnMyProfile";
            this.btnMyProfile.Size = new System.Drawing.Size(150, 40);
            this.btnMyProfile.TabIndex = 0;
            this.btnMyProfile.Text = "My Profile";
            this.toolTip1.SetToolTip(this.btnMyProfile, "View and edit your client profile.");
            this.btnMyProfile.UseVisualStyleBackColor = false;
            this.btnMyProfile.Click += new System.EventHandler(this.btnMyProfile_Click);
            // splitContainer1
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 130);
            this.splitContainer1.Name = "splitContainer1";
            // splitContainer1.Panel1
            this.splitContainer1.Panel1.Controls.Add(this.dgvMyCases);
            this.splitContainer1.Panel1.Controls.Add(this.lblMyCases);
            this.splitContainer1.Panel1.Padding = new System.Windows.Forms.Padding(10);
            // splitContainer1.Panel2
            this.splitContainer1.Panel2.Controls.Add(this.dgvMyInvoices);
            this.splitContainer1.Panel2.Controls.Add(this.lblMyInvoices);
            this.splitContainer1.Panel2.Padding = new System.Windows.Forms.Padding(10);
            this.splitContainer1.Size = new System.Drawing.Size(900, 420);
            this.splitContainer1.SplitterDistance = 450;
            this.splitContainer1.TabIndex = 2;
            // lblMyCases
            this.lblMyCases.AutoSize = true;
            this.lblMyCases.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMyCases.Location = new System.Drawing.Point(10, 10);
            this.lblMyCases.Name = "lblMyCases";
            this.lblMyCases.Size = new System.Drawing.Size(81, 21);
            this.lblMyCases.TabIndex = 0;
            this.lblMyCases.Text = "My Cases";
            // dgvMyCases
            this.dgvMyCases.AllowUserToAddRows = false;
            this.dgvMyCases.AllowUserToDeleteRows = false;
            this.dgvMyCases.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyCases.BackgroundColor = System.Drawing.Color.White;
            this.dgvMyCases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyCases.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCaseNumber,
            this.colTitle,
            this.colLawyer,
            this.colStatus});
            this.dgvMyCases.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvMyCases.Location = new System.Drawing.Point(10, 40);
            this.dgvMyCases.Name = "dgvMyCases";
            this.dgvMyCases.ReadOnly = true;
            this.dgvMyCases.RowHeadersVisible = false;
            this.dgvMyCases.Size = new System.Drawing.Size(430, 370);
            this.dgvMyCases.TabIndex = 1;
            // colCaseNumber
            this.colCaseNumber.HeaderText = "Case #";
            this.colCaseNumber.Name = "colCaseNumber";
            this.colCaseNumber.ReadOnly = true;
            // colTitle
            this.colTitle.HeaderText = "Title";
            this.colTitle.Name = "colTitle";
            this.colTitle.ReadOnly = true;
            // colLawyer
            this.colLawyer.HeaderText = "Lawyer";
            this.colLawyer.Name = "colLawyer";
            this.colLawyer.ReadOnly = true;
            // colStatus
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // lblMyInvoices
            this.lblMyInvoices.AutoSize = true;
            this.lblMyInvoices.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMyInvoices.Location = new System.Drawing.Point(10, 10);
            this.lblMyInvoices.Name = "lblMyInvoices";
            this.lblMyInvoices.Size = new System.Drawing.Size(100, 21);
            this.lblMyInvoices.TabIndex = 0;
            this.lblMyInvoices.Text = "My Invoices";
            // dgvMyInvoices
            this.dgvMyInvoices.AllowUserToAddRows = false;
            this.dgvMyInvoices.AllowUserToDeleteRows = false;
            this.dgvMyInvoices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyInvoices.BackgroundColor = System.Drawing.Color.White;
            this.dgvMyInvoices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyInvoices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colInvoiceCase,
            this.colAmount,
            this.colDueDate,
            this.colInvStatus});
            this.dgvMyInvoices.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvMyInvoices.Location = new System.Drawing.Point(10, 40);
            this.dgvMyInvoices.Name = "dgvMyInvoices";
            this.dgvMyInvoices.ReadOnly = true;
            this.dgvMyInvoices.RowHeadersVisible = false;
            this.dgvMyInvoices.Size = new System.Drawing.Size(426, 370);
            this.dgvMyInvoices.TabIndex = 1;
            // colInvoiceCase
            this.colInvoiceCase.HeaderText = "Case #";
            this.colInvoiceCase.Name = "colInvoiceCase";
            this.colInvoiceCase.ReadOnly = true;
            // colAmount
            this.colAmount.HeaderText = "Amount";
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            this.colAmount.DefaultCellStyle.Format = "C2";
            this.colAmount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // colDueDate
            this.colDueDate.HeaderText = "Due Date";
            this.colDueDate.Name = "colDueDate";
            this.colDueDate.ReadOnly = true;
            this.colDueDate.DefaultCellStyle.Format = "yyyy-MM-dd";
            // colInvStatus
            this.colInvStatus.HeaderText = "Status";
            this.colInvStatus.Name = "colInvStatus";
            this.colInvStatus.ReadOnly = true;
            // ClientDashboardForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnLogout;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ClientDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Client Portal";
            this.Load += new System.EventHandler(this.ClientDashboardForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyCases)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyInvoices)).EndInit();
            this.ResumeLayout(false);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
        }
        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnMyProfile;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label lblMyCases;
        private System.Windows.Forms.DataGridView dgvMyCases;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaseNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLawyer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblMyInvoices;
        private System.Windows.Forms.DataGridView dgvMyInvoices;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceCase;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvStatus;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
