using System.Collections.Generic;

namespace LawFirm.Core.Interfaces
{
    /// <summary>
    /// Defines analytical and reporting operations across the system.
    /// </summary>
    /// <remarks>
    /// OCP: New reports can be added here and implemented without modifying existing domain logic.
    /// SRP: Dedicated interface for aggregate/reporting queries, separated from transactional CRUD interfaces.
    /// </remarks>
    public interface IReportsRepository
    {
        /// <summary>
        /// Gets the count of cases grouped by their status (Open, Closed, etc.).
        /// </summary>
        Dictionary<string, int> GetCasesByStatus();

        /// <summary>
        /// Gets the total number of cases assigned to each lawyer.
        /// </summary>
        List<(string LawyerName, int CaseCount)> GetCasesByLawyer();

        /// <summary>
        /// Gets the number of new cases opened grouped by month for a given year.
        /// Returns month name as string (e.g., "January") and the count.
        /// </summary>
        List<(string Month, int NewCases)> GetCasesOverTime(int year);

        /// <summary>
        /// Gets the total revenue (sum of amounts for all 'Paid' invoices).
        /// </summary>
        decimal GetTotalRevenue();

        /// <summary>
        /// Gets the total count of overdue cases (cases that have at least one Unpaid invoice past its due date).
        /// </summary>
        int GetOverdueCaseCount();
    }
}
