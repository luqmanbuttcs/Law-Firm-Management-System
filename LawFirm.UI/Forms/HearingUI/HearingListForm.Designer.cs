namespace LawFirm.UI.Forms.HearingUI
{
    partial class HearingListForm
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
            this.btnSchedule = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnOutcome = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.dgvHearings = new System.Windows.Forms.DataGridView();
            this.colHearingID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHearingDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOutcome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTop.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHearings)).BeginInit();
            this.SuspendLayout();
            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(25, 25, 112);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(900, 70);
            this.pnlTop.TabIndex = 0;
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(860, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Hearings";
            // pnlButtons
            this.pnlButtons.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pnlButtons.Controls.Add(this.btnSchedule);
            this.pnlButtons.Controls.Add(this.btnEdit);
            this.pnlButtons.Controls.Add(this.btnOutcome);
            this.pnlButtons.Controls.Add(this.btnDelete);
            this.pnlButtons.Controls.Add(this.btnBack);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 70);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(900, 55);
            this.pnlButtons.TabIndex = 1;
            // btnSchedule
            this.btnSchedule.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnSchedule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSchedule.FlatAppearance.BorderSize = 0;
            this.btnSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSchedule.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSchedule.ForeColor = System.Drawing.Color.White;
            this.btnSchedule.Location = new System.Drawing.Point(20, 10);
            this.btnSchedule.Name = "btnSchedule";
            this.btnSchedule.Size = new System.Drawing.Size(140, 35);
            this.btnSchedule.TabIndex = 0;
            this.btnSchedule.Text = "+ Schedule New";
            this.toolTip1.SetToolTip(this.btnSchedule, "Schedule a new hearing.");
            this.btnSchedule.UseVisualStyleBackColor = false;
            this.btnSchedule.Click += new System.EventHandler(this.btnSchedule_Click);
            // btnEdit
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(30, 144, 255);
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(180, 10);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 35);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "Edit";
            this.toolTip1.SetToolTip(this.btnEdit, "Edit the selected hearing.");
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // btnOutcome
            this.btnOutcome.BackColor = System.Drawing.Color.FromArgb(255, 165, 0);
            this.btnOutcome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOutcome.FlatAppearance.BorderSize = 0;
            this.btnOutcome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOutcome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOutcome.ForeColor = System.Drawing.Color.White;
            this.btnOutcome.Location = new System.Drawing.Point(300, 10);
            this.btnOutcome.Name = "btnOutcome";
            this.btnOutcome.Size = new System.Drawing.Size(150, 35);
            this.btnOutcome.TabIndex = 2;
            this.btnOutcome.Text = "Record Outcome";
            this.toolTip1.SetToolTip(this.btnOutcome, "Record the outcome of the selected hearing.");
            this.btnOutcome.UseVisualStyleBackColor = false;
            this.btnOutcome.Click += new System.EventHandler(this.btnOutcome_Click);
            // btnDelete
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(470, 10);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete";
            this.toolTip1.SetToolTip(this.btnDelete, "Delete the selected hearing.");
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // btnBack
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(590, 10);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 35);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "← Back";
            this.toolTip1.SetToolTip(this.btnBack, "Go back to the previous screen.");
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // dgvHearings
            this.dgvHearings.AllowUserToAddRows = false;
            this.dgvHearings.AllowUserToDeleteRows = false;
            this.dgvHearings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHearings.BackgroundColor = System.Drawing.Color.White;
            this.dgvHearings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHearings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHearings.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 58, 64);
            this.dgvHearings.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvHearings.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvHearings.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(52, 58, 64);
            this.dgvHearings.ColumnHeadersHeight = 40;
            this.dgvHearings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHearings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colHearingID, this.colHearingDate, this.colLocation, this.colNotes, this.colOutcome });
            this.dgvHearings.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvHearings.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(200, 220, 255);
            this.dgvHearings.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvHearings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHearings.EnableHeadersVisualStyles = false;
            this.dgvHearings.GridColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.dgvHearings.Location = new System.Drawing.Point(0, 125);
            this.dgvHearings.MultiSelect = false;
            this.dgvHearings.Name = "dgvHearings";
            this.dgvHearings.ReadOnly = true;
            this.dgvHearings.RowHeadersVisible = false;
            this.dgvHearings.RowTemplate.Height = 35;
            this.dgvHearings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHearings.Size = new System.Drawing.Size(900, 375);
            this.dgvHearings.TabIndex = 2;
            this.toolTip1.SetToolTip(this.dgvHearings, "Double-click a row to edit details.");
            this.dgvHearings.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHearings_CellDoubleClick);
            // colHearingID
            this.colHearingID.HeaderText = "ID";
            this.colHearingID.Name = "colHearingID";
            this.colHearingID.Visible = false;
            // colHearingDate
            this.colHearingDate.HeaderText = "Hearing Date";
            this.colHearingDate.Name = "colHearingDate";
            this.colHearingDate.FillWeight = 90;
            this.colHearingDate.DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";
            // colLocation
            this.colLocation.HeaderText = "Location";
            this.colLocation.Name = "colLocation";
            this.colLocation.FillWeight = 120;
            // colNotes
            this.colNotes.HeaderText = "Notes";
            this.colNotes.Name = "colNotes";
            this.colNotes.FillWeight = 140;
            // colOutcome
            this.colOutcome.HeaderText = "Outcome";
            this.colOutcome.Name = "colOutcome";
            this.colOutcome.FillWeight = 140;
            // HearingListForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.dgvHearings);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "HearingListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hearings";
            this.Load += new System.EventHandler(this.HearingListForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHearings)).EndInit();
            this.ResumeLayout(false);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
        }
        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnSchedule;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnOutcome;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DataGridView dgvHearings;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHearingID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHearingDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOutcome;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
