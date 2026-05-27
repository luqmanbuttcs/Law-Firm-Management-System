namespace LawFirm.UI.Forms.LawyerUI
{
    partial class LawyerDashboardForm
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
            this.btnViewCase = new System.Windows.Forms.Button();
            this.btnUploadDoc = new System.Windows.Forms.Button();
            this.btnScheduleHearing = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lblMyCases = new System.Windows.Forms.Label();
            this.dgvMyCases = new System.Windows.Forms.DataGridView();
            this.colCaseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCaseNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblUpcomingHearings = new System.Windows.Forms.Label();
            this.dgvUpcomingHearings = new System.Windows.Forms.DataGridView();
            this.colHearingCase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTop.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyCases)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcomingHearings)).BeginInit();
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
            this.lblTitle.Text = "Lawyer Dashboard";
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
            this.lblWelcome.Text = "Welcome, Lawyer";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // pnlButtons
            this.pnlButtons.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pnlButtons.Controls.Add(this.btnMyProfile);
            this.pnlButtons.Controls.Add(this.btnViewCase);
            this.pnlButtons.Controls.Add(this.btnUploadDoc);
            this.pnlButtons.Controls.Add(this.btnScheduleHearing);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 70);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(900, 60);
            this.pnlButtons.TabIndex = 1;
            // btnViewCase
            this.btnViewCase.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnViewCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewCase.FlatAppearance.BorderSize = 0;
            this.btnViewCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewCase.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewCase.ForeColor = System.Drawing.Color.White;
            this.btnViewCase.Location = new System.Drawing.Point(20, 10);
            this.btnViewCase.Name = "btnViewCase";
            this.btnViewCase.Size = new System.Drawing.Size(150, 40);
            this.btnViewCase.TabIndex = 0;
            this.btnViewCase.Text = "View Full Case";
            this.toolTip1.SetToolTip(this.btnViewCase, "Open the selected case details.");
            this.btnViewCase.UseVisualStyleBackColor = false;
            this.btnViewCase.Click += new System.EventHandler(this.btnViewCase_Click);
            // btnUploadDoc
            this.btnUploadDoc.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnUploadDoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUploadDoc.FlatAppearance.BorderSize = 0;
            this.btnUploadDoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadDoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUploadDoc.ForeColor = System.Drawing.Color.White;
            this.btnUploadDoc.Location = new System.Drawing.Point(180, 10);
            this.btnUploadDoc.Name = "btnUploadDoc";
            this.btnUploadDoc.Size = new System.Drawing.Size(150, 40);
            this.btnUploadDoc.TabIndex = 1;
            this.btnUploadDoc.Text = "Upload Document";
            this.toolTip1.SetToolTip(this.btnUploadDoc, "Upload a new document for the selected case.");
            this.btnUploadDoc.UseVisualStyleBackColor = false;
            this.btnUploadDoc.Click += new System.EventHandler(this.btnUploadDoc_Click);
            // btnScheduleHearing
            this.btnScheduleHearing.BackColor = System.Drawing.Color.FromArgb(30, 144, 255);
            this.btnScheduleHearing.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnScheduleHearing.FlatAppearance.BorderSize = 0;
            this.btnScheduleHearing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScheduleHearing.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnScheduleHearing.ForeColor = System.Drawing.Color.White;
            this.btnScheduleHearing.Location = new System.Drawing.Point(340, 10);
            this.btnScheduleHearing.Name = "btnScheduleHearing";
            this.btnScheduleHearing.Size = new System.Drawing.Size(150, 40);
            this.btnScheduleHearing.TabIndex = 2;
            this.btnScheduleHearing.Text = "Schedule Hearing";
            this.toolTip1.SetToolTip(this.btnScheduleHearing, "Schedule a new hearing for the selected case.");
            this.btnScheduleHearing.UseVisualStyleBackColor = false;
            this.btnScheduleHearing.Click += new System.EventHandler(this.btnScheduleHearing_Click);
            // btnMyProfile
            this.btnMyProfile.BackColor = System.Drawing.Color.DarkOrange;
            this.btnMyProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMyProfile.FlatAppearance.BorderSize = 0;
            this.btnMyProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyProfile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMyProfile.ForeColor = System.Drawing.Color.White;
            this.btnMyProfile.Location = new System.Drawing.Point(500, 10);
            this.btnMyProfile.Name = "btnMyProfile";
            this.btnMyProfile.Size = new System.Drawing.Size(150, 40);
            this.btnMyProfile.TabIndex = 3;
            this.btnMyProfile.Text = "My Profile";
            this.toolTip1.SetToolTip(this.btnMyProfile, "View and edit your lawyer profile.");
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
            this.splitContainer1.Panel2.Controls.Add(this.dgvUpcomingHearings);
            this.splitContainer1.Panel2.Controls.Add(this.lblUpcomingHearings);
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
            this.colCaseID,
            this.colCaseNumber,
            this.colTitle,
            this.colStatus});
            this.dgvMyCases.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvMyCases.Location = new System.Drawing.Point(10, 40);
            this.dgvMyCases.MultiSelect = false;
            this.dgvMyCases.Name = "dgvMyCases";
            this.dgvMyCases.ReadOnly = true;
            this.dgvMyCases.RowHeadersVisible = false;
            this.dgvMyCases.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyCases.Size = new System.Drawing.Size(430, 370);
            this.dgvMyCases.TabIndex = 1;
            // colCaseID
            this.colCaseID.HeaderText = "ID";
            this.colCaseID.Name = "colCaseID";
            this.colCaseID.ReadOnly = true;
            this.colCaseID.Visible = false;
            // colCaseNumber
            this.colCaseNumber.HeaderText = "Case #";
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
            // lblUpcomingHearings
            this.lblUpcomingHearings.AutoSize = true;
            this.lblUpcomingHearings.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUpcomingHearings.Location = new System.Drawing.Point(10, 10);
            this.lblUpcomingHearings.Name = "lblUpcomingHearings";
            this.lblUpcomingHearings.Size = new System.Drawing.Size(162, 21);
            this.lblUpcomingHearings.TabIndex = 0;
            this.lblUpcomingHearings.Text = "Upcoming Hearings";
            // dgvUpcomingHearings
            this.dgvUpcomingHearings.AllowUserToAddRows = false;
            this.dgvUpcomingHearings.AllowUserToDeleteRows = false;
            this.dgvUpcomingHearings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUpcomingHearings.BackgroundColor = System.Drawing.Color.White;
            this.dgvUpcomingHearings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpcomingHearings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHearingCase,
            this.colDate,
            this.colLocation});
            this.dgvUpcomingHearings.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvUpcomingHearings.Location = new System.Drawing.Point(10, 40);
            this.dgvUpcomingHearings.Name = "dgvUpcomingHearings";
            this.dgvUpcomingHearings.ReadOnly = true;
            this.dgvUpcomingHearings.RowHeadersVisible = false;
            this.dgvUpcomingHearings.Size = new System.Drawing.Size(426, 370);
            this.dgvUpcomingHearings.TabIndex = 1;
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
            // LawyerDashboardForm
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
            this.Name = "LawyerDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lawyer Dashboard";
            this.Load += new System.EventHandler(this.LawyerDashboardForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyCases)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcomingHearings)).EndInit();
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
        private System.Windows.Forms.Button btnViewCase;
        private System.Windows.Forms.Button btnUploadDoc;
        private System.Windows.Forms.Button btnScheduleHearing;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label lblMyCases;
        private System.Windows.Forms.DataGridView dgvMyCases;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaseID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaseNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblUpcomingHearings;
        private System.Windows.Forms.DataGridView dgvUpcomingHearings;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHearingCase;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocation;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
