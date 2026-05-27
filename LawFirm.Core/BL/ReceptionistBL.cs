using System;

namespace LawFirm.Core.BL
{
    /// <summary>
    /// Represents a receptionist (staff) in the Law Firm Management System.
    /// Inherits all user fields from <see cref="UserBL"/> with no additional fields.
    /// </summary>
    public class ReceptionistBL : UserBL
    {
        /// <summary>
        /// Initializes a new instance of <see cref="ReceptionistBL"/> with default values.
        /// </summary>
        public ReceptionistBL() : base()
        {
            this.role = "Receptionist";
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ReceptionistBL"/> with core profile fields.
        /// </summary>
        public ReceptionistBL(int userID, string name, string username,
                              string email, string phone, string cnic)
            : base(userID, name, username, email, phone, cnic, "Receptionist")
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ReceptionistBL"/> for sign-in purposes.
        /// </summary>
        public ReceptionistBL(string username, string passwordHash)
            : base(username, passwordHash)
        {
            this.role = "Receptionist";
        }

        /// <summary>
        /// Returns the role for this user type. Always returns "Receptionist".
        /// </summary>
        public override string GetRole()
        {
            return "Receptionist";
        }
    }
}
