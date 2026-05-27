namespace LawFirm.UI.Forms.CaseUI
{
    partial class CaseListForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnNewCase = new System.Windows.Forms.Button();
            this.btnViewEdit = new System.Windows.Forms.Button();
            this.btnCloseCase = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvCases = new System.Windows.Forms.DataGridView();
            this.colCaseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCaseNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLawyerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOpenedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTop.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCases)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(25, 25, 112);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblFilter);
            this.pnlTop.Controls.Add(this.cmbStatusFilter);
            this.pnlTop.Controls.Add(this.lblSearch);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1050, 80);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(260, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Case Management";
            // 
            // lblFilter
            // 
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFilter.ForeColor = System.Drawing.Color.White;
            this.lblFilter.Location = new System.Drawing.Point(350, 17);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(50, 20);
            this.lblFilter.TabIndex = 1;
            this.lblFilter.Text = "Status:";
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Items.AddRange(new object[] { "All", "Open", "In Progress", "Closed", "On Hold", "Dismissed" });
            this.cmbStatusFilter.Location = new System.Drawing.Point(405, 14);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(140, 25);
            this.cmbStatusFilter.TabIndex = 2;
            this.toolTip1.SetToolTip(this.cmbStatusFilter, "Filter cases by status.");
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbStatusFilter_SelectedIndexChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSearch.ForeColor = System.Drawing.Color.White;
            this.lblSearch.Location = new System.Drawing.Point(580, 17);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(55, 20);
            this.lblSearch.TabIndex = 3;
            this.lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(640, 14);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search case number, title...";
            this.txtSearch.Size = new System.Drawing.Size(390, 25);
            this.txtSearch.TabIndex = 4;
            this.toolTip1.SetToolTip(this.txtSearch, "Type to search cases by number or title.");
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // pnlButtons
            // 
            this.pnlButtons.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pnlButtons.Controls.Add(this.btnNewCase);
            this.pnlButtons.Controls.Add(this.btnViewEdit);
            this.pnlButtons.Controls.Add(this.btnCloseCase);
            this.pnlButtons.Controls.Add(this.btnRefresh);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 80);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(1050, 55);
            this.pnlButtons.TabIndex = 1;
            // 
            // btnNewCase
            // 
            this.btnNewCase.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnNewCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewCase.FlatAppearance.BorderSize = 0;
            this.btnNewCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewCase.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNewCase.ForeColor = System.Drawing.Color.White;
            this.btnNewCase.Location = new System.Drawing.Point(20, 10);
            this.btnNewCase.Name = "btnNewCase";
            this.btnNewCase.Size = new System.Drawing.Size(130, 35);
            this.btnNewCase.TabIndex = 0;
            this.btnNewCase.Text = "+ New Case";
            this.toolTip1.SetToolTip(this.btnNewCase, "Add a new case.");
            this.btnNewCase.UseVisualStyleBackColor = false;
            this.btnNewCase.Click += new System.EventHandler(this.btnNewCase_Click);
            // 
            // btnViewEdit
            // 
            this.btnViewEdit.BackColor = System.Drawing.Color.FromArgb(30, 144, 255);
            this.btnViewEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewEdit.FlatAppearance.BorderSize = 0;
            this.btnViewEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewEdit.ForeColor = System.Drawing.Color.White;
            this.btnViewEdit.Location = new System.Drawing.Point(170, 10);
            this.btnViewEdit.Name = "btnViewEdit";
            this.btnViewEdit.Size = new System.Drawing.Size(120, 35);
            this.btnViewEdit.TabIndex = 1;
            this.btnViewEdit.Text = "View / Edit";
            this.toolTip1.SetToolTip(this.btnViewEdit, "View or edit the selected case.");
            this.btnViewEdit.UseVisualStyleBackColor = false;
            this.btnViewEdit.Click += new System.EventHandler(this.btnViewEdit_Click);
            // 
            // btnCloseCase
            // 
            this.btnCloseCase.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnCloseCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCloseCase.FlatAppearance.BorderSize = 0;
            this.btnCloseCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseCase.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCloseCase.ForeColor = System.Drawing.Color.White;
            this.btnCloseCase.Location = new System.Drawing.Point(310, 10);
            this.btnCloseCase.Name = "btnCloseCase";
            this.btnCloseCase.Size = new System.Drawing.Size(120, 35);
            this.btnCloseCase.TabIndex = 2;
            this.btnCloseCase.Text = "Close Case";
            this.toolTip1.SetToolTip(this.btnCloseCase, "Close the selected case.");
            this.btnCloseCase.UseVisualStyleBackColor = false;
            this.btnCloseCase.Click += new System.EventHandler(this.btnCloseCase_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(450, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 35);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.toolTip1.SetToolTip(this.btnRefresh, "Refresh the case list.");
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvCases
            // 
            this.dgvCases.AllowUserToAddRows = false;
            this.dgvCases.AllowUserToDeleteRows = false;
            this.dgvCases.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCases.BackgroundColor = System.Drawing.Color.White;
            this.dgvCases.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCases.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCases.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 58, 64);
            this.dgvCases.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvCases.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvCases.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(52, 58, 64);
            this.dgvCases.ColumnHeadersHeight = 40;
            this.dgvCases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCases.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colCaseID, this.colCaseNumber, this.colTitle,
                this.colClientName, this.colLawyerName, this.colStatus, this.colOpenedDate
            });
            this.dgvCases.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvCases.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(200, 220, 255);
            this.dgvCases.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvCases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCases.EnableHeadersVisualStyles = false;
            this.dgvCases.GridColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.dgvCases.Location = new System.Drawing.Point(0, 135);
            this.dgvCases.MultiSelect = false;
            this.dgvCases.Name = "dgvCases";
            this.dgvCases.ReadOnly = true;
            this.dgvCases.RowHeadersVisible = false;
            this.dgvCases.RowTemplate.Height = 35;
            this.dgvCases.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCases.Size = new System.Drawing.Size(1050, 415);
            this.dgvCases.TabIndex = 2;
            this.toolTip1.SetToolTip(this.dgvCases, "Double-click a row to view/edit details.");
            this.dgvCases.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCases_CellDoubleClick);
            // 
            // colCaseID (hidden)
            // 
            this.colCaseID.HeaderText = "ID";
            this.colCaseID.Name = "colCaseID";
            this.colCaseID.ReadOnly = true;
            this.colCaseID.Visible = false;
            // 
            // colCaseNumber
            // 
            this.colCaseNumber.HeaderText = "Case Number";
            this.colCaseNumber.Name = "colCaseNumber";
            this.colCaseNumber.ReadOnly = true;
            this.colCaseNumber.FillWeight = 90;
            // 
            // colTitle
            // 
            this.colTitle.HeaderText = "Title";
            this.colTitle.Name = "colTitle";
            this.colTitle.ReadOnly = true;
            this.colTitle.FillWeight = 140;
            // 
            // colClientName
            // 
            this.colClientName.HeaderText = "Client";
            this.colClientName.Name = "colClientName";
            this.colClientName.ReadOnly = true;
            this.colClientName.FillWeight = 100;
            // 
            // colLawyerName
            // 
            this.colLawyerName.HeaderText = "Lawyer";
            this.colLawyerName.Name = "colLawyerName";
            this.colLawyerName.ReadOnly = true;
            this.colLawyerName.FillWeight = 100;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.FillWeight = 70;
            // 
            // colOpenedDate
            // 
            this.colOpenedDate.HeaderText = "Opened";
            this.colOpenedDate.Name = "colOpenedDate";
            this.colOpenedDate.ReadOnly = true;
            this.colOpenedDate.FillWeight = 70;
            this.colOpenedDate.DefaultCellStyle.Format = "yyyy-MM-dd";
            // 
            // CaseListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 550);
            this.Controls.Add(this.dgvCases);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "CaseListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Case Management — Law Firm Management System";
            this.Load += new System.EventHandler(this.CaseListForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCases)).EndInit();
            this.ResumeLayout(false);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnNewCase;
        private System.Windows.Forms.Button btnViewEdit;
        private System.Windows.Forms.Button btnCloseCase;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvCases;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaseID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaseNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClientName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLawyerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOpenedDate;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
