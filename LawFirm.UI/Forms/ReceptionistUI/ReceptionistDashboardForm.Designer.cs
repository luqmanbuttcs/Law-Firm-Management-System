namespace LawFirm.UI.Forms.ReceptionistUI
{
    partial class ReceptionistDashboardForm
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
            this.btnAddClient = new System.Windows.Forms.Button();
            this.btnViewCases = new System.Windows.Forms.Button();
            this.lblHearingsToday = new System.Windows.Forms.Label();
            this.dgvHearings = new System.Windows.Forms.DataGridView();
            this.colHearingCase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTop.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHearings)).BeginInit();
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
            this.lblTitle.Size = new System.Drawing.Size(300, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Receptionist Dashboard";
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
            this.lblWelcome.Text = "Welcome, Receptionist";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // pnlButtons
            this.pnlButtons.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pnlButtons.Controls.Add(this.btnAddClient);
            this.pnlButtons.Controls.Add(this.btnViewCases);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 70);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(900, 60);
            this.pnlButtons.TabIndex = 1;
            // btnAddClient
            this.btnAddClient.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnAddClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddClient.FlatAppearance.BorderSize = 0;
            this.btnAddClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddClient.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddClient.ForeColor = System.Drawing.Color.White;
            this.btnAddClient.Location = new System.Drawing.Point(20, 10);
            this.btnAddClient.Name = "btnAddClient";
            this.btnAddClient.Size = new System.Drawing.Size(150, 40);
            this.btnAddClient.TabIndex = 0;
            this.btnAddClient.Text = "+ Add New Client";
            this.toolTip1.SetToolTip(this.btnAddClient, "Register a new client in the system.");
            this.btnAddClient.UseVisualStyleBackColor = false;
            this.btnAddClient.Click += new System.EventHandler(this.btnAddClient_Click);
            // btnViewCases
            this.btnViewCases.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnViewCases.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewCases.FlatAppearance.BorderSize = 0;
            this.btnViewCases.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewCases.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewCases.ForeColor = System.Drawing.Color.White;
            this.btnViewCases.Location = new System.Drawing.Point(180, 10);
            this.btnViewCases.Name = "btnViewCases";
            this.btnViewCases.Size = new System.Drawing.Size(150, 40);
            this.btnViewCases.TabIndex = 1;
            this.btnViewCases.Text = "View Cases";
            this.toolTip1.SetToolTip(this.btnViewCases, "View the firm's open cases.");
            this.btnViewCases.UseVisualStyleBackColor = false;
            this.btnViewCases.Click += new System.EventHandler(this.btnViewCases_Click);
            // lblHearingsToday
            this.lblHearingsToday.AutoSize = true;
            this.lblHearingsToday.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHearingsToday.Location = new System.Drawing.Point(16, 150);
            this.lblHearingsToday.Name = "lblHearingsToday";
            this.lblHearingsToday.Size = new System.Drawing.Size(162, 21);
            this.lblHearingsToday.TabIndex = 2;
            this.lblHearingsToday.Text = "Upcoming Hearings";
            // dgvHearings
            this.dgvHearings.AllowUserToAddRows = false;
            this.dgvHearings.AllowUserToDeleteRows = false;
            this.dgvHearings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHearings.BackgroundColor = System.Drawing.Color.White;
            this.dgvHearings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHearings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHearingCase,
            this.colDate,
            this.colLocation});
            this.dgvHearings.Location = new System.Drawing.Point(20, 180);
            this.dgvHearings.Name = "dgvHearings";
            this.dgvHearings.ReadOnly = true;
            this.dgvHearings.RowHeadersVisible = false;
            this.dgvHearings.Size = new System.Drawing.Size(850, 300);
            this.dgvHearings.TabIndex = 3;
            // colHearingCase
            this.colHearingCase.HeaderText = "Case #";
            this.colHearingCase.Name = "colHearingCase";
            this.colHearingCase.ReadOnly = true;
            // colDate
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // colLocation
            this.colLocation.HeaderText = "Location";
            this.colLocation.Name = "colLocation";
            this.colLocation.ReadOnly = true;
            // ReceptionistDashboardForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnLogout;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.dgvHearings);
            this.Controls.Add(this.lblHearingsToday);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ReceptionistDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Receptionist Dashboard";
            this.Load += new System.EventHandler(this.ReceptionistDashboardForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHearings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
        }
        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnAddClient;
        private System.Windows.Forms.Button btnViewCases;
        private System.Windows.Forms.Label lblHearingsToday;
        private System.Windows.Forms.DataGridView dgvHearings;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHearingCase;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocation;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
