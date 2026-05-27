using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using LawFirm.Core.Interfaces;
using LawFirm.UI.Utility;

namespace LawFirm.UI.Forms.ReportsUI
{
    public partial class ReportsForm : Form
    {
        private readonly IReportsRepository reportsRepo;

        public ReportsForm()
        {
            InitializeComponent();
            reportsRepo = ObjectHandler.GetReportsRepository();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            // Security check
            if (!Session.IsAdmin())
            {
                MessageBox.Show("Access denied. Admin privileges required.", "Security", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            LoadAllReports();
        }

        private void LoadAllReports()
        {
            // Polish: WaitCursor pattern and global try-catch wrapper
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            btnRefresh.Enabled = false;
            btnExport.Enabled = false;

            try
            {
                // Load Cases by Status
                var byStatus = reportsRepo.GetCasesByStatus();
                dgvCasesByStatus.Rows.Clear();
                foreach (var kvp in byStatus)
                {
                    dgvCasesByStatus.Rows.Add(kvp.Key, kvp.Value);
                }

                // Load Cases by Lawyer
                var byLawyer = reportsRepo.GetCasesByLawyer();
                dgvCasesByLawyer.Rows.Clear();
                foreach (var item in byLawyer)
                {
                    dgvCasesByLawyer.Rows.Add(item.LawyerName, item.CaseCount);
                }

                // Load Revenue & Overdue info
                decimal totalRev = reportsRepo.GetTotalRevenue();
                int overdueCount = reportsRepo.GetOverdueCaseCount();

                lblTotalRevenue.Text = $"Total Revenue: {totalRev:C2}";
                lblOverdueCases.Text = $"Cases with Overdue Bills: {overdueCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading reports: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
                btnRefresh.Enabled = true;
                btnExport.Enabled = true;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllReports();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            DataGridView targetDgv = null;
            if (tabControlReports.SelectedTab == tabCasesByStatus)
                targetDgv = dgvCasesByStatus;
            else if (tabControlReports.SelectedTab == tabCasesByLawyer)
                targetDgv = dgvCasesByLawyer;
            else
            {
                MessageBox.Show("No tabular data to export on this tab.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (targetDgv.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.Title = "Export Report";
                sfd.FileName = "ReportExport.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExportGridToCsv(targetDgv, sfd.FileName);
                }
            }
        }

        private void ExportGridToCsv(DataGridView dgv, string filePath)
        {
            Cursor originalCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                StringBuilder sb = new StringBuilder();

                // Headers
                string[] headers = new string[dgv.Columns.Count];
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    headers[i] = EscapeCsv(dgv.Columns[i].HeaderText);
                }
                sb.AppendLine(string.Join(",", headers));

                // Rows
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    string[] cells = new string[dgv.Columns.Count];
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        cells[i] = EscapeCsv(row.Cells[i].Value?.ToString() ?? "");
                    }
                    sb.AppendLine(string.Join(",", cells));
                }

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Export successful.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during export: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = originalCursor;
            }
        }

        private string EscapeCsv(string cell)
        {
            if (cell.Contains(",") || cell.Contains("\"") || cell.Contains("\n"))
            {
                cell = cell.Replace("\"", "\"\"");
                return $"\"{cell}\"";
            }
            return cell;
        }
    }
}
