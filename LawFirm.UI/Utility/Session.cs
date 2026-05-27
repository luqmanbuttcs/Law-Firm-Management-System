using LawFirm.Core.BL;

namespace LawFirm.UI.Utility
{
    /// <summary>
    /// Manages the current logged-in user session state globally for the UI layer.
    /// </summary>
    public static class Session
    {
        /// <summary>
        /// Gets or sets the currently authenticated user.
        /// Can be a subtype: AdminBL, LawyerBL, ClientBL, or ReceptionistBL.
        /// </summary>
        public static UserBL CurrentUser { get; set; }

        public static bool IsAdmin() => CurrentUser?.GetRole() == "Admin";
        public static bool IsLawyer() => CurrentUser?.GetRole() == "Lawyer";
        public static bool IsClient() => CurrentUser?.GetRole() == "Client";
        public static bool IsReceptionist() => CurrentUser?.GetRole() == "Receptionist";

        /// <summary>
        /// Gets the current user's ID safely. Returns 0 if no user is logged in.
        /// </summary>
        public static int GetCurrentUserID() => CurrentUser?.GetUserID() ?? 0;

        /// <summary>
        /// Gets the current user's role string. Returns empty string if no user is logged in.
        /// </summary>
        public static string GetCurrentUserRole() => CurrentUser?.GetRole() ?? string.Empty;
    }
}
