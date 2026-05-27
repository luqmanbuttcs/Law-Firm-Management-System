using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;

namespace LawFirm.Core.DL.DB
{
    /// <summary>
    /// SQL Server implementation for analytical and reporting queries.
    /// </summary>
    public class ReportsRepositoryDB : IReportsRepository
    {
        public Dictionary<string, int> GetCasesByStatus()
        {
            var dict = new Dictionary<string, int>();
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT Status, COUNT(*) AS StatusCount 
                                     FROM Cases 
                                     GROUP BY Status";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dict.Add(reader["Status"].ToString(), Convert.ToInt32(reader["StatusCount"]));
                        }
                    }
                }
            }
            catch (Exception) { }
            return dict;
        }

        public List<(string LawyerName, int CaseCount)> GetCasesByLawyer()
        {
            var list = new List<(string LawyerName, int CaseCount)>();
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT u.Name, COUNT(c.CaseID) AS CaseCount 
                                     FROM Cases c
                                     INNER JOIN Lawyers l ON c.LawyerID = l.LawyerID
                                     INNER JOIN Users u ON l.UserID = u.UserID
                                     GROUP BY u.Name
                                     ORDER BY CaseCount DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add((reader["Name"].ToString(), Convert.ToInt32(reader["CaseCount"])));
                        }
                    }
                }
            }
            catch (Exception) { }
            return list;
        }

        public List<(string Month, int NewCases)> GetCasesOverTime(int year)
        {
            var list = new List<(string Month, int NewCases)>();
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT DATENAME(month, OpenedDate) AS MonthName, 
                                            MONTH(OpenedDate) AS MonthNum, 
                                            COUNT(*) AS NewCases 
                                     FROM Cases 
                                     WHERE YEAR(OpenedDate) = @Year 
                                     GROUP BY DATENAME(month, OpenedDate), MONTH(OpenedDate)
                                     ORDER BY MonthNum ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Year", year);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add((reader["MonthName"].ToString(), Convert.ToInt32(reader["NewCases"])));
                            }
                        }
                    }
                }
            }
            catch (Exception) { }
            return list;
        }

        public decimal GetTotalRevenue()
        {
            decimal total = 0;
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT ISNULL(SUM(Amount), 0) AS TotalRev 
                                     FROM Invoices 
                                     WHERE Status = 'Paid'";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        total = Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception) { }
            return total;
        }

        public int GetOverdueCaseCount()
        {
            int count = 0;
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT COUNT(DISTINCT CaseID) 
                                     FROM Invoices 
                                     WHERE (Status = 'Unpaid' OR Status = 'Overdue') 
                                       AND DueDate < CAST(GETDATE() AS DATE)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        count = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception) { }
            return count;
        }
    }
}
