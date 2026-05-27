using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;

namespace LawFirm.Core.DL.DB
{
    /// <summary>
    /// SQL Server implementation of <see cref="IInvoiceRepository"/>.
    /// Uses JOINs to resolve CaseNumber and ClientName.
    /// </summary>
    public class InvoiceRepositoryDB : IInvoiceRepository
    {
        private const string FullSelect =
            @"SELECT i.InvoiceID, i.CaseID, cs.CaseNumber,
                     i.ClientID, u.Name AS ClientName,
                     i.Amount, i.IssuedDate, i.DueDate, i.Status, i.Notes
              FROM Invoices i
              INNER JOIN Cases cs ON i.CaseID = cs.CaseID
              INNER JOIN Clients cl ON i.ClientID = cl.ClientID
              INNER JOIN Users u ON cl.UserID = u.UserID";

        public bool GenerateInvoice(InvoiceBL inv)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Invoices 
                        (CaseID, ClientID, Amount, IssuedDate, DueDate, Status, Notes)
                        VALUES 
                        (@CaseID, @ClientID, @Amount, @IssuedDate, @DueDate, @Status, @Notes)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CaseID", inv.GetCaseID());
                        cmd.Parameters.AddWithValue("@ClientID", inv.GetClientID());
                        cmd.Parameters.AddWithValue("@Amount", inv.GetAmount());
                        cmd.Parameters.AddWithValue("@IssuedDate", inv.GetIssuedDate());
                        cmd.Parameters.AddWithValue("@DueDate", inv.GetDueDate());
                        cmd.Parameters.AddWithValue("@Status", inv.GetStatus());
                        cmd.Parameters.AddWithValue("@Notes", (object)inv.GetNotes() ?? DBNull.Value);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public InvoiceBL GetInvoiceByID(int invoiceID)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = FullSelect + " WHERE i.InvoiceID = @InvoiceID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceID", invoiceID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                return BuildFromReader(reader);
                        }
                    }
                }
            }
            catch (Exception) { }
            return null;
        }

        public List<InvoiceBL> GetAllInvoices()
        {
            return ExecuteList(FullSelect + " ORDER BY i.IssuedDate DESC", null);
        }

        public List<InvoiceBL> GetInvoicesByClient(int clientID)
        {
            return ExecuteList(
                FullSelect + " WHERE i.ClientID = @ClientID ORDER BY i.IssuedDate DESC",
                cmd => cmd.Parameters.AddWithValue("@ClientID", clientID));
        }

        public List<InvoiceBL> GetInvoicesByCase(int caseID)
        {
            return ExecuteList(
                FullSelect + " WHERE i.CaseID = @CaseID ORDER BY i.IssuedDate DESC",
                cmd => cmd.Parameters.AddWithValue("@CaseID", caseID));
        }

        public bool MarkAsPaid(int invoiceID)
        {
            return ExecuteUpdate("UPDATE Invoices SET Status = 'Paid' WHERE InvoiceID = @InvoiceID", invoiceID);
        }

        public bool CancelInvoice(int invoiceID)
        {
            return ExecuteUpdate("UPDATE Invoices SET Status = 'Cancelled' WHERE InvoiceID = @InvoiceID", invoiceID);
        }

        public List<InvoiceBL> GetOverdueInvoices()
        {
            // Checks for Unpaid invoices where DueDate is earlier than today
            return ExecuteList(
                FullSelect + " WHERE (i.Status = 'Unpaid' OR i.Status = 'Overdue') AND i.DueDate < CAST(GETDATE() AS DATE) ORDER BY i.DueDate ASC",
                null);
        }

        // ── Private Helpers ──

        private bool ExecuteUpdate(string query, int invoiceID)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceID", invoiceID);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        private List<InvoiceBL> ExecuteList(string query, Action<SqlCommand> addParams)
        {
            List<InvoiceBL> list = new List<InvoiceBL>();
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        addParams?.Invoke(cmd);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                list.Add(BuildFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception) { }
            return list;
        }

        private InvoiceBL BuildFromReader(SqlDataReader reader)
        {
            return new InvoiceBL(
                Convert.ToInt32(reader["InvoiceID"]),
                Convert.ToInt32(reader["CaseID"]),
                reader["CaseNumber"].ToString(),
                Convert.ToInt32(reader["ClientID"]),
                reader["ClientName"].ToString(),
                Convert.ToDecimal(reader["Amount"]),
                Convert.ToDateTime(reader["IssuedDate"]),
                Convert.ToDateTime(reader["DueDate"]),
                reader["Status"].ToString(),
                reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString()
            );
        }
    }
}
