using System;
using System.Collections.Generic;
using LawFirm.Core.BL;

namespace LawFirm.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for lawyer-specific CRUD operations
    /// in the Data Access layer.
    /// </summary>
    /// <remarks>
    /// <para>ISP: This interface is separate from <see cref="IUserRepository"/>
    /// and <see cref="IClientRepository"/>. Lawyer forms depend only on this contract.</para>
    /// <para>OCP: New query methods can be added without modifying existing signatures.</para>
    /// </remarks>
    public interface ILawyerRepository
    {
        /// <summary>
        /// Registers a new lawyer by inserting into both Users and Lawyers tables.
        /// The plain-text password is hashed with BCrypt before storage.
        /// </summary>
        /// <param name="lawyer">A <see cref="LawyerBL"/> with all profile and lawyer-specific data.</param>
        /// <param name="plainPassword">The plain-text password to hash.</param>
        /// <returns><c>true</c> if the lawyer was created successfully; otherwise, <c>false</c>.</returns>
        bool AddLawyer(LawyerBL lawyer, string plainPassword);

        /// <summary>
        /// Retrieves a single lawyer by their LawyerID, joining Users and Lawyers tables.
        /// </summary>
        /// <param name="lawyerID">The unique lawyer identifier.</param>
        /// <returns>A populated <see cref="LawyerBL"/> if found; otherwise, <c>null</c>.</returns>
        LawyerBL GetLawyerByID(int lawyerID);

        /// <summary>
        /// Retrieves all active lawyers (where Users.IsActive = 1).
        /// </summary>
        /// <returns>A list of <see cref="LawyerBL"/> objects; empty list if none found.</returns>
        List<LawyerBL> GetAllActiveLawyers();

        /// <summary>
        /// Retrieves a lightweight list of active lawyers (LawyerID + Name only)
        /// for populating ComboBox dropdowns in case assignment forms.
        /// </summary>
        /// <returns>A list of <see cref="LawyerBL"/> with only LawyerID and Name populated.</returns>
        List<LawyerBL> GetAllLawyersForAssignment();

        /// <summary>
        /// Searches for lawyers whose Name or Specialization contains the keyword.
        /// Only returns active lawyers.
        /// </summary>
        /// <param name="keyword">The search term to match.</param>
        /// <returns>A list of matching <see cref="LawyerBL"/> objects; empty list if none found.</returns>
        List<LawyerBL> SearchLawyers(string keyword);

        /// <summary>
        /// Updates an existing lawyer's profile data in both Users and Lawyers tables.
        /// </summary>
        /// <param name="lawyer">A <see cref="LawyerBL"/> with updated field values.</param>
        /// <returns><c>true</c> if the update succeeded; otherwise, <c>false</c>.</returns>
        bool UpdateLawyer(LawyerBL lawyer);

        /// <summary>
        /// Soft-deletes a lawyer by setting Users.IsActive = 0.
        /// </summary>
        /// <param name="lawyerID">The unique lawyer identifier to deactivate.</param>
        /// <returns><c>true</c> if the deactivation succeeded; otherwise, <c>false</c>.</returns>
        bool DeactivateLawyer(int lawyerID);
    }
}
