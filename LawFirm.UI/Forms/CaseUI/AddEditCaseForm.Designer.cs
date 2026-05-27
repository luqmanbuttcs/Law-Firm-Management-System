namespace LawFirm.UI.Forms.CaseUI
{
    partial class AddEditCaseForm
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
            this.pnlMain = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCaseNumber = new System.Windows.Forms.Label();
            this.txtCaseNumber = new System.Windows.Forms.TextBox();
            this.lblCaseTitle = new System.Windows.Forms.Label();
            this.txtCaseTitle = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblClient = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.lblLawyer = new System.Windows.Forms.Label();
            this.cmbLawyer = new System.Windows.Forms.ComboBox();
            this.lblOpenedDate = new System.Windows.Forms.Label();
            this.dtpOpenedDate = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.lblTitle);
            this.pnlMain.Controls.Add(this.lblCaseNumber);
            this.pnlMain.Controls.Add(this.txtCaseNumber);
            this.pnlMain.Controls.Add(this.lblCaseTitle);
            this.pnlMain.Controls.Add(this.txtCaseTitle);
            this.pnlMain.Controls.Add(this.lblDescription);
            this.pnlMain.Controls.Add(this.txtDescription);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblClient);
            this.pnlMain.Controls.Add(this.cmbClient);
            this.pnlMain.Controls.Add(this.lblLawyer);
            this.pnlMain.Controls.Add(this.cmbLawyer);
            this.pnlMain.Controls.Add(this.lblOpenedDate);
            this.pnlMain.Controls.Add(this.dtpOpenedDate);
            this.pnlMain.Controls.Add(this.btnSave);
            this.pnlMain.Controls.Add(this.btnCancel);
            this.pnlMain.Location = new System.Drawing.Point(50, 15);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(500, 630);
            this.pnlMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(25, 25, 112);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(460, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "New Case";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCaseNumber
            // 
            this.lblCaseNumber.AutoSize = true;
            this.lblCaseNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCaseNumber.Location = new System.Drawing.Point(40, 70);
            this.lblCaseNumber.Name = "lblCaseNumber";
            this.lblCaseNumber.Size = new System.Drawing.Size(83, 17);
            this.lblCaseNumber.TabIndex = 1;
            this.lblCaseNumber.Text = "Case Number";
            // 
            // txtCaseNumber
            // 
            this.txtCaseNumber.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.txtCaseNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCaseNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCaseNumber.Location = new System.Drawing.Point(40, 90);
            this.txtCaseNumber.Name = "txtCaseNumber";
            this.txtCaseNumber.ReadOnly = true;
            this.txtCaseNumber.Size = new System.Drawing.Size(420, 25);
            this.txtCaseNumber.TabIndex = 2;
            this.txtCaseNumber.Text = "(Auto-generated)";
            // 
            // lblCaseTitle
            // 
            this.lblCaseTitle.AutoSize = true;
            this.lblCaseTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCaseTitle.Location = new System.Drawing.Point(40, 125);
            this.lblCaseTitle.Name = "lblCaseTitle";
            this.lblCaseTitle.Size = new System.Drawing.Size(32, 17);
            this.lblCaseTitle.TabIndex = 3;
            this.lblCaseTitle.Text = "Title";
            // 
            // txtCaseTitle
            // 
            this.txtCaseTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCaseTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCaseTitle.Location = new System.Drawing.Point(40, 145);
            this.txtCaseTitle.Name = "txtCaseTitle";
            this.txtCaseTitle.Size = new System.Drawing.Size(420, 25);
            this.txtCaseTitle.TabIndex = 4;
            this.toolTip1.SetToolTip(this.txtCaseTitle, "Enter a short, descriptive title for the case.");
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescription.Location = new System.Drawing.Point(40, 180);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(73, 17);
            this.lblDescription.TabIndex = 5;
            this.lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDescription.Location = new System.Drawing.Point(40, 200);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(420, 70);
            this.txtDescription.TabIndex = 6;
            this.toolTip1.SetToolTip(this.txtDescription, "Enter detailed notes about the case.");
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.Location = new System.Drawing.Point(40, 280);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(43, 17);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] { "Open", "In Progress", "On Hold", "Dismissed" });
            this.cmbStatus.Location = new System.Drawing.Point(40, 300);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(420, 25);
            this.cmbStatus.TabIndex = 8;
            this.toolTip1.SetToolTip(this.cmbStatus, "Select the current status of the case.");
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblClient.Location = new System.Drawing.Point(40, 335);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(42, 17);
            this.lblClient.TabIndex = 9;
            this.lblClient.Text = "Client";
            // 
            // cmbClient
            // 
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Location = new System.Drawing.Point(40, 355);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(420, 25);
            this.cmbClient.TabIndex = 10;
            this.toolTip1.SetToolTip(this.cmbClient, "Select the client associated with this case.");
            // 
            // lblLawyer
            // 
            this.lblLawyer.AutoSize = true;
            this.lblLawyer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLawyer.Location = new System.Drawing.Point(40, 390);
            this.lblLawyer.Name = "lblLawyer";
            this.lblLawyer.Size = new System.Drawing.Size(50, 17);
            this.lblLawyer.TabIndex = 11;
            this.lblLawyer.Text = "Lawyer";
            // 
            // cmbLawyer
            // 
            this.cmbLawyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLawyer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLawyer.FormattingEnabled = true;
            this.cmbLawyer.Location = new System.Drawing.Point(40, 410);
            this.cmbLawyer.Name = "cmbLawyer";
            this.cmbLawyer.Size = new System.Drawing.Size(420, 25);
            this.cmbLawyer.TabIndex = 12;
            this.toolTip1.SetToolTip(this.cmbLawyer, "Assign a lead lawyer to this case.");
            // 
            // lblOpenedDate
            // 
            this.lblOpenedDate.AutoSize = true;
            this.lblOpenedDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblOpenedDate.Location = new System.Drawing.Point(40, 445);
            this.lblOpenedDate.Name = "lblOpenedDate";
            this.lblOpenedDate.Size = new System.Drawing.Size(82, 17);
            this.lblOpenedDate.TabIndex = 13;
            this.lblOpenedDate.Text = "Opened Date";
            // 
            // dtpOpenedDate
            // 
            this.dtpOpenedDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpOpenedDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOpenedDate.Location = new System.Drawing.Point(40, 465);
            this.dtpOpenedDate.Name = "dtpOpenedDate";
            this.dtpOpenedDate.Size = new System.Drawing.Size(420, 25);
            this.dtpOpenedDate.TabIndex = 14;
            this.toolTip1.SetToolTip(this.dtpOpenedDate, "Select the date this case was officially opened.");
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(40, 520);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(200, 40);
            this.btnSave.TabIndex = 15;
            this.btnSave.Text = "Save";
            this.toolTip1.SetToolTip(this.btnSave, "Save the case details.");
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(260, 520);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(200, 40);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // AddEditCaseForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(600, 670);
            this.Controls.Add(this.pnlMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEditCaseForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Case Form";
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCaseNumber;
        private System.Windows.Forms.TextBox txtCaseNumber;
        private System.Windows.Forms.Label lblCaseTitle;
        private System.Windows.Forms.TextBox txtCaseTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.Label lblLawyer;
        private System.Windows.Forms.ComboBox cmbLawyer;
        private System.Windows.Forms.Label lblOpenedDate;
        private System.Windows.Forms.DateTimePicker dtpOpenedDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
