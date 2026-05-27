using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.HearingUI
{
    /// <summary>
    /// Displays hearings for a specific case. Opened from CaseListForm.
    /// </summary>
    public partial class HearingListForm : Form
    {
        private readonly IHearingRepository hearingRepository;
        private readonly int caseID;
        private readonly string caseNumber;

        /// <summary>
        /// Initializes the hearing list for a specific case.
        /// </summary>
        /// <param name="caseID">The case to show hearings for.</param>
        /// <param name="caseNumber">The case number to display in the title bar.</param>
        public HearingListForm(int caseID, string caseNumber)
        {
            InitializeComponent();
            hearingRepository = ObjectHandler.GetHearingRepository();
            this.caseID = caseID;
            this.caseNumber = caseNumber;
            this.Text = $"Hearings — Case {caseNumber}";
            lblTitle.Text = $"Hearings for {caseNumber}";
        }

        private void HearingListForm_Load(object sender, EventArgs e)
        {
            LoadHearings();
        }

        private void LoadHearings()
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                List<HearingBL> hearings = hearingRepository.GetHearingsByCase(caseID);
                dgvHearings.Rows.Clear();
                foreach (var h in hearings)
                {
                    dgvHearings.Rows.Add(
                        h.GetHearingID(),
                        h.GetHearingDate(),
                        h.GetLocation(),
                        h.GetNotes(),
                        h.GetOutcome()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading hearings: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            AddEditHearingForm form = new AddEditHearingForm(caseID);
            if (form.ShowDialog() == DialogResult.OK)
                LoadHearings();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelected();
        }

        private void dgvHearings_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditSelected();
        }

        private void EditSelected()
        {
            if (dgvHearings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a hearing.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvHearings.SelectedRows[0];
            HearingBL hearing = new HearingBL(
                Convert.ToInt32(row.Cells["colHearingID"].Value),
                caseID,
                caseNumber,
                Convert.ToDateTime(row.Cells["colHearingDate"].Value),
                row.Cells["colLocation"].Value.ToString(),
                row.Cells["colNotes"].Value?.ToString() ?? string.Empty,
                row.Cells["colOutcome"].Value?.ToString() ?? string.Empty
            );

            AddEditHearingForm form = new AddEditHearingForm(hearing);
            if (form.ShowDialog() == DialogResult.OK)
                LoadHearings();
        }

        private void btnOutcome_Click(object sender, EventArgs e)
        {
            if (dgvHearings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a hearing.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int hearingID = Convert.ToInt32(dgvHearings.SelectedRows[0].Cells["colHearingID"].Value);
            string currentOutcome = dgvHearings.SelectedRows[0].Cells["colOutcome"].Value?.ToString() ?? "";

            string outcome = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter the hearing outcome:", "Record Outcome", currentOutcome);

            if (!string.IsNullOrWhiteSpace(outcome))
            {
                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (hearingRepository.RecordOutcome(hearingID, outcome))
                    {
                        MessageBox.Show("Outcome recorded.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadHearings();
                    }
                    else
                    {
                        MessageBox.Show("Failed to record outcome.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error recording outcome: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvHearings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a hearing.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int hearingID = Convert.ToInt32(dgvHearings.SelectedRows[0].Cells["colHearingID"].Value);

            if (MessageBox.Show("Are you sure you want to delete this hearing?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Cursor originalCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (hearingRepository.DeleteHearing(hearingID))
                    {
                        MessageBox.Show("Hearing deleted.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadHearings();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete hearing.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting hearing: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = originalCursor;
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
