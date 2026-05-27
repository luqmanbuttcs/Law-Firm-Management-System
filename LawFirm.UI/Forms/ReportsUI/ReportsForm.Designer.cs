namespace LawFirm.UI.Forms.ReportsUI
{
    partial class ReportsForm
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
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabControlReports = new System.Windows.Forms.TabControl();
            this.tabCasesByStatus = new System.Windows.Forms.TabPage();
            this.dgvCasesByStatus = new System.Windows.Forms.DataGridView();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabCasesByLawyer = new System.Windows.Forms.TabPage();
            this.dgvCasesByLawyer = new System.Windows.Forms.DataGridView();
            this.colLawyerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLawyerCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabRevenue = new System.Windows.Forms.TabPage();
            this.lblOverdueCases = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.pnlTop.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.tabControlReports.SuspendLayout();
            this.tabCasesByStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCasesByStatus)).BeginInit();
            this.tabCasesByLawyer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCasesByLawyer)).BeginInit();
            this.tabRevenue.SuspendLayout();
            this.SuspendLayout();
            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(25, 25, 112);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(800, 70);
            this.pnlTop.TabIndex = 0;
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "System Reports";
            // pnlButtons
            this.pnlButtons.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pnlButtons.Controls.Add(this.btnExport);
            this.pnlButtons.Controls.Add(this.btnRefresh);
            this.pnlButtons.Controls.Add(this.btnClose);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 70);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(800, 60);
            this.pnlButtons.TabIndex = 1;
            // btnExport
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(20, 10);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(150, 40);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Export to CSV";
            this.toolTip1.SetToolTip(this.btnExport, "Export the currently visible report to a CSV file.");
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(30, 144, 255);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(180, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 40);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.toolTip1.SetToolTip(this.btnRefresh, "Reload all reporting data from the database.");
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(310, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 40);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.toolTip1.SetToolTip(this.btnClose, "Close the reports window.");
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // tabControlReports
            this.tabControlReports.Controls.Add(this.tabCasesByStatus);
            this.tabControlReports.Controls.Add(this.tabCasesByLawyer);
            this.tabControlReports.Controls.Add(this.tabRevenue);
            this.tabControlReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlReports.Location = new System.Drawing.Point(0, 130);
            this.tabControlReports.Name = "tabControlReports";
            this.tabControlReports.SelectedIndex = 0;
            this.tabControlReports.Size = new System.Drawing.Size(800, 320);
            this.tabControlReports.TabIndex = 2;
            // tabCasesByStatus
            this.tabCasesByStatus.Controls.Add(this.dgvCasesByStatus);
            this.tabCasesByStatus.Location = new System.Drawing.Point(4, 26);
            this.tabCasesByStatus.Name = "tabCasesByStatus";
            this.tabCasesByStatus.Padding = new System.Windows.Forms.Padding(3);
            this.tabCasesByStatus.Size = new System.Drawing.Size(792, 290);
            this.tabCasesByStatus.TabIndex = 0;
            this.tabCasesByStatus.Text = "Cases by Status";
            this.tabCasesByStatus.UseVisualStyleBackColor = true;
            // dgvCasesByStatus
            this.dgvCasesByStatus.AllowUserToAddRows = false;
            this.dgvCasesByStatus.AllowUserToDeleteRows = false;
            this.dgvCasesByStatus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCasesByStatus.BackgroundColor = System.Drawing.Color.White;
            this.dgvCasesByStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCasesByStatus.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colStatus,
            this.colCount});
            this.dgvCasesByStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCasesByStatus.Location = new System.Drawing.Point(3, 3);
            this.dgvCasesByStatus.Name = "dgvCasesByStatus";
            this.dgvCasesByStatus.ReadOnly = true;
            this.dgvCasesByStatus.RowHeadersVisible = false;
            this.dgvCasesByStatus.Size = new System.Drawing.Size(786, 284);
            this.dgvCasesByStatus.TabIndex = 0;
            // colStatus
            this.colStatus.HeaderText = "Case Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // colCount
            this.colCount.HeaderText = "Total Count";
            this.colCount.Name = "colCount";
            this.colCount.ReadOnly = true;
            // tabCasesByLawyer
            this.tabCasesByLawyer.Controls.Add(this.dgvCasesByLawyer);
            this.tabCasesByLawyer.Location = new System.Drawing.Point(4, 26);
            this.tabCasesByLawyer.Name = "tabCasesByLawyer";
            this.tabCasesByLawyer.Padding = new System.Windows.Forms.Padding(3);
            this.tabCasesByLawyer.Size = new System.Drawing.Size(792, 290);
            this.tabCasesByLawyer.TabIndex = 1;
            this.tabCasesByLawyer.Text = "Cases by Lawyer";
            this.tabCasesByLawyer.UseVisualStyleBackColor = true;
            // dgvCasesByLawyer
            this.dgvCasesByLawyer.AllowUserToAddRows = false;
            this.dgvCasesByLawyer.AllowUserToDeleteRows = false;
            this.dgvCasesByLawyer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCasesByLawyer.BackgroundColor = System.Drawing.Color.White;
            this.dgvCasesByLawyer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCasesByLawyer.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLawyerName,
            this.colLawyerCount});
            this.dgvCasesByLawyer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCasesByLawyer.Location = new System.Drawing.Point(3, 3);
            this.dgvCasesByLawyer.Name = "dgvCasesByLawyer";
            this.dgvCasesByLawyer.ReadOnly = true;
            this.dgvCasesByLawyer.RowHeadersVisible = false;
            this.dgvCasesByLawyer.Size = new System.Drawing.Size(786, 284);
            this.dgvCasesByLawyer.TabIndex = 1;
            // colLawyerName
            this.colLawyerName.HeaderText = "Lawyer Name";
            this.colLawyerName.Name = "colLawyerName";
            this.colLawyerName.ReadOnly = true;
            // colLawyerCount
            this.colLawyerCount.HeaderText = "Total Assigned Cases";
            this.colLawyerCount.Name = "colLawyerCount";
            this.colLawyerCount.ReadOnly = true;
            // tabRevenue
            this.tabRevenue.Controls.Add(this.lblOverdueCases);
            this.tabRevenue.Controls.Add(this.lblTotalRevenue);
            this.tabRevenue.Location = new System.Drawing.Point(4, 26);
            this.tabRevenue.Name = "tabRevenue";
            this.tabRevenue.Padding = new System.Windows.Forms.Padding(3);
            this.tabRevenue.Size = new System.Drawing.Size(792, 290);
            this.tabRevenue.TabIndex = 2;
            this.tabRevenue.Text = "Revenue Summary";
            this.tabRevenue.UseVisualStyleBackColor = true;
            // lblOverdueCases
            this.lblOverdueCases.AutoSize = true;
            this.lblOverdueCases.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblOverdueCases.Location = new System.Drawing.Point(30, 80);
            this.lblOverdueCases.Name = "lblOverdueCases";
            this.lblOverdueCases.Size = new System.Drawing.Size(182, 21);
            this.lblOverdueCases.TabIndex = 1;
            this.lblOverdueCases.Text = "Cases with Overdue Bills:";
            // lblTotalRevenue
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.lblTotalRevenue.Location = new System.Drawing.Point(30, 30);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(203, 25);
            this.lblTotalRevenue.TabIndex = 0;
            this.lblTotalRevenue.Text = "Total Revenue: $0.00";
            // ReportsForm
            this.AcceptButton = this.btnRefresh;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControlReports);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reports";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.tabControlReports.ResumeLayout(false);
            this.tabCasesByStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCasesByStatus)).EndInit();
            this.tabCasesByLawyer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCasesByLawyer)).EndInit();
            this.tabRevenue.ResumeLayout(false);
            this.tabRevenue.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TabControl tabControlReports;
        private System.Windows.Forms.TabPage tabCasesByStatus;
        private System.Windows.Forms.DataGridView dgvCasesByStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCount;
        private System.Windows.Forms.TabPage tabCasesByLawyer;
        private System.Windows.Forms.DataGridView dgvCasesByLawyer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLawyerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLawyerCount;
        private System.Windows.Forms.TabPage tabRevenue;
        private System.Windows.Forms.Label lblOverdueCases;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
