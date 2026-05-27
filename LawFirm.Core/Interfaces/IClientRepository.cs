using System;
using System.Collections.Generic;
using LawFirm.Core.BL;

namespace LawFirm.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for client-specific CRUD operations
    /// in the Data Access layer.
    /// </summary>
    /// <remarks>
    /// <para>ISP: This interface is separate from <see cref="IUserRepository"/>.
    /// Client forms depend only on this contract, never on auth methods.</para>
    /// <para>OCP: New query methods (e.g., SearchByCity) can be added without
    /// modifying existing method signatures.</para>
    /// </remarks>
    public interface IClientRepository
    {
        /// <summary>
        /// Registers a new client by inserting into both the Users and Clients tables.
        /// The plain-text password is hashed with BCrypt before storage.
        /// </summary>
        /// <param name="client">A <see cref="ClientBL"/> with all profile and client-specific data.</param>
        /// <param name="plainPassword">The plain-text password to hash.</param>
        /// <returns><c>true</c> if the client was created successfully; otherwise, <c>false</c>.</returns>
        bool AddClient(ClientBL client, string plainPassword);

        /// <summary>
        /// Retrieves a single client by their ClientID, joining Users and Clients tables.
        /// </summary>
        /// <param name="clientID">The unique client identifier.</param>
        /// <returns>A populated <see cref="ClientBL"/> if found; otherwise, <c>null</c>.</returns>
        ClientBL GetClientByID(int clientID);

        /// <summary>
        /// Retrieves all active clients (where Users.IsActive = 1).
        /// </summary>
        /// <returns>A list of <see cref="ClientBL"/> objects; empty list if none found.</returns>
        List<ClientBL> GetAllActiveClients();

        /// <summary>
        /// Searches for clients whose Name or Email contains the keyword.
        /// Only returns active clients.
        /// </summary>
        /// <param name="keyword">The search term to match against Name or Email.</param>
        /// <returns>A list of matching <see cref="ClientBL"/> objects; empty list if none found.</returns>
        List<ClientBL> SearchClients(string keyword);

        /// <summary>
        /// Updates an existing client's profile data in both Users and Clients tables.
        /// </summary>
        /// <param name="client">A <see cref="ClientBL"/> with updated field values.</param>
        /// <returns><c>true</c> if the update succeeded; otherwise, <c>false</c>.</returns>
        bool UpdateClient(ClientBL client);

        /// <summary>
        /// Soft-deletes a client by setting Users.IsActive = 0.
        /// The record remains in the database for audit purposes.
        /// </summary>
        /// <param name="clientID">The unique client identifier to deactivate.</param>
        /// <returns><c>true</c> if the deactivation succeeded; otherwise, <c>false</c>.</returns>
        bool DeactivateClient(int clientID);
    }
}
