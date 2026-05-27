using System;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.HearingUI
{
    /// <summary>
    /// Form for scheduling a new hearing or editing an existing one.
    /// Validates hearing date is in the future (Add mode only).
    /// </summary>
    public partial class AddEditHearingForm : Form
    {
        private readonly IHearingRepository hearingRepository;
        private readonly HearingBL currentHearing;
        private readonly int caseID;
        private readonly bool isEditMode;

        /// <summary>
        /// Constructor for Add mode — schedule new hearing for a case.
        /// </summary>
        /// <param name="caseID">The case to schedule a hearing for.</param>
        public AddEditHearingForm(int caseID)
        {
            InitializeComponent();
            hearingRepository = ObjectHandler.GetHearingRepository();
            this.caseID = caseID;
            isEditMode = false;
            lblTitle.Text = "Schedule Hearing";

            // Default to tomorrow at 10 AM
            dtpHearingDate.Value = DateTime.Today.AddDays(1).AddHours(10);

            // Outcome field disabled in Add mode
            txtOutcome.Enabled = false;
            txtOutcome.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        }

        /// <summary>
        /// Constructor for Edit mode.
        /// </summary>
        /// <param name="hearing">The hearing to edit.</param>
        public AddEditHearingForm(HearingBL hearing)
        {
            InitializeComponent();
            hearingRepository = ObjectHandler.GetHearingRepository();
            currentHearing = hearing;
            caseID = hearing.GetCaseID();
            isEditMode = true;
            lblTitle.Text = "Edit Hearing";

            PopulateFields();
        }

        /// <summary>
        /// Fills form fields from existing hearing data.
        /// </summary>
        private void PopulateFields()
        {
            if (currentHearing == null) return;
            dtpHearingDate.Value = currentHearing.GetHearingDate();
            txtLocation.Text = currentHearing.GetLocation();
            txtNotes.Text = currentHearing.GetNotes();
            txtOutcome.Text = currentHearing.GetOutcome();
            txtOutcome.Enabled = true; // Allow outcome editing
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                if (isEditMode)
                    UpdateHearing();
                else
                    ScheduleHearing();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>
        /// Validates inputs. On Add mode, checks hearing date is in the future.
        /// </summary>
        private bool ValidateInputs()
        {
            if (Validations.IsNullOrEmpty(txtLocation.Text.Trim()))
                return ShowError("Location is required.", txtLocation);

            // Only validate future date on Add mode
            if (!isEditMode)
            {
                if (!Validations.IsHearingDateFuture(dtpHearingDate.Value))
                    return ShowError("Hearing date must be in the future.", dtpHearingDate);
            }

            return true;
        }

        private bool ShowError(string message, Control control)
        {
            MessageBox.Show(message, "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        /// <summary>
        /// Schedules a new hearing.
        /// </summary>
        private void ScheduleHearing()
        {
            HearingBL hearing = new HearingBL(caseID);
            hearing.SetHearingDate(dtpHearingDate.Value);
            hearing.SetLocation(txtLocation.Text.Trim());
            hearing.SetNotes(txtNotes.Text.Trim());

            if (hearingRepository.ScheduleHearing(hearing))
            {
                MessageBox.Show("Hearing scheduled successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Failed to schedule hearing.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates an existing hearing's date, location, and notes.
        /// </summary>
        private void UpdateHearing()
        {
            currentHearing.SetHearingDate(dtpHearingDate.Value);
            currentHearing.SetLocation(txtLocation.Text.Trim());
            currentHearing.SetNotes(txtNotes.Text.Trim());

            bool hearingOk = hearingRepository.UpdateHearing(currentHearing);

            // If outcome was changed, update that separately
            bool outcomeOk = true;
            string newOutcome = txtOutcome.Text.Trim();
            if (newOutcome != currentHearing.GetOutcome() && !string.IsNullOrEmpty(newOutcome))
            {
                outcomeOk = hearingRepository.RecordOutcome(currentHearing.GetHearingID(), newOutcome);
            }

            if (hearingOk && outcomeOk)
            {
                MessageBox.Show("Hearing updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Failed to update hearing.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
