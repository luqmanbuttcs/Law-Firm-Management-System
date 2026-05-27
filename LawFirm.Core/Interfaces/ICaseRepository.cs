using System;
using System.Collections.Generic;
using LawFirm.Core.BL;

namespace LawFirm.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for case-related CRUD operations
    /// in the Data Access layer.
    /// </summary>
    /// <remarks>
    /// <para>ISP: This interface handles only case operations.
    /// Client/Lawyer lookups are in their own interfaces.</para>
    /// <para>OCP: New query methods (e.g., GetCasesByStatus) can be added
    /// without modifying existing signatures.</para>
    /// </remarks>
    public interface ICaseRepository
    {
        /// <summary>
        /// Creates a new case record with an auto-generated case number.
        /// </summary>
        /// <param name="c">A <see cref="CaseBL"/> with case details (CaseNumber is generated).</param>
        /// <returns><c>true</c> if the case was created successfully; otherwise, <c>false</c>.</returns>
        bool CreateCase(CaseBL c);

        /// <summary>
        /// Retrieves a single case by CaseID with joined Client and Lawyer names.
        /// </summary>
        /// <param name="caseID">The unique case identifier.</param>
        /// <returns>A populated <see cref="CaseBL"/> if found; otherwise, <c>null</c>.</returns>
        CaseBL GetCaseByID(int caseID);

        /// <summary>
        /// Retrieves all cases with joined Client and Lawyer names.
        /// </summary>
        /// <returns>A list of all <see cref="CaseBL"/> objects.</returns>
        List<CaseBL> GetAllCases();

        /// <summary>
        /// Retrieves all cases for a specific client.
        /// </summary>
        /// <param name="clientID">The client identifier.</param>
        /// <returns>A list of <see cref="CaseBL"/> objects for the client.</returns>
        List<CaseBL> GetCasesByClient(int clientID);

        /// <summary>
        /// Retrieves all cases assigned to a specific lawyer.
        /// </summary>
        /// <param name="lawyerID">The lawyer identifier.</param>
        /// <returns>A list of <see cref="CaseBL"/> objects assigned to the lawyer.</returns>
        List<CaseBL> GetCasesByLawyer(int lawyerID);

        /// <summary>
        /// Searches cases by CaseNumber, Title, or Description containing the keyword.
        /// </summary>
        /// <param name="keyword">The search term.</param>
        /// <returns>A list of matching <see cref="CaseBL"/> objects.</returns>
        List<CaseBL> SearchCases(string keyword);

        /// <summary>
        /// Updates the status of an existing case.
        /// </summary>
        /// <param name="caseID">The case identifier.</param>
        /// <param name="status">The new status string.</param>
        /// <returns><c>true</c> if the update succeeded; otherwise, <c>false</c>.</returns>
        bool UpdateCaseStatus(int caseID, string status);

        /// <summary>
        /// Reassigns a case to a different lawyer.
        /// </summary>
        /// <param name="caseID">The case identifier.</param>
        /// <param name="lawyerID">The new lawyer identifier.</param>
        /// <returns><c>true</c> if the assignment succeeded; otherwise, <c>false</c>.</returns>
        bool AssignLawyer(int caseID, int lawyerID);

        /// <summary>
        /// Closes a case by setting Status = 'Closed' and ClosedDate = today.
        /// </summary>
        /// <param name="caseID">The case identifier.</param>
        /// <returns><c>true</c> if the case was closed; otherwise, <c>false</c>.</returns>
        bool CloseCase(int caseID);

        /// <summary>
        /// Gets the next available sequence number for case number generation
        /// in the given year.
        /// </summary>
        /// <param name="year">The 4-digit year.</param>
        /// <returns>The next sequence number (e.g., 1 if no cases exist for that year).</returns>
        int GetNextCaseSequence(int year);
    }
}
