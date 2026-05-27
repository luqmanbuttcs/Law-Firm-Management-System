using System;
using LawFirm.Core.BL;

namespace LawFirm.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for user authentication and lookup operations
    /// in the Data Access layer.
    /// </summary>
    /// <remarks>
    /// <para>ISP: This interface contains only the minimum methods needed
    /// for authentication. CRUD operations for user management belong in
    /// a separate interface (e.g., IUserManagementRepository).</para>
    /// <para>DIP: Business and Presentation layers depend on this abstraction,
    /// not on concrete database classes.</para>
    /// </remarks>
    public interface IUserRepository
    {
        /// <summary>
        /// Authenticates a user by verifying their credentials against the database.
        /// </summary>
        /// <param name="user">
        /// A <see cref="UserBL"/> instance containing the username and password hash
        /// (typically created via the sign-in constructor).
        /// </param>
        /// <returns>
        /// A fully populated <see cref="UserBL"/> (or subclass) if authentication succeeds;
        /// otherwise, <c>null</c>.
        /// </returns>
        UserBL SignIn(UserBL user);

        /// <summary>
        /// Retrieves a user record by their username.
        /// </summary>
        /// <param name="username">The unique username to search for.</param>
        /// <returns>
        /// A fully populated <see cref="UserBL"/> if found; otherwise, <c>null</c>.
        /// </returns>
        UserBL GetByUsername(string username);

        /// <summary>
        /// Checks whether a given username already exists in the database.
        /// Used during registration to prevent duplicate usernames.
        /// </summary>
        /// <param name="username">The username to check.</param>
        /// <returns>
        /// <c>true</c> if the username is already taken; otherwise, <c>false</c>.
        /// </returns>
        bool UsernameExists(string username);

        /// <summary>
        /// Registers a new user in the database, hashing the plain-text password
        /// and inserting into the appropriate role table (Clients, Lawyers, etc.).
        /// </summary>
        /// <param name="user">A <see cref="UserBL"/> (or subclass) containing user profile data.</param>
        /// <param name="plainPassword">The plain-text password to be hashed before storage.</param>
        /// <returns>
        /// <c>true</c> if the user was successfully created; otherwise, <c>false</c>.
        /// </returns>
        bool AddUser(UserBL user, string plainPassword);
    }
}
