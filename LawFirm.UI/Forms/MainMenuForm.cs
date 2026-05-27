using System;
using System.Windows.Forms;
using LawFirm.Core.BL;
using LawFirm.UI.Forms.AdminUI;
using LawFirm.UI.Forms.ClientUI;
using LawFirm.UI.Forms.LawyerUI;
using LawFirm.UI.Forms.ReceptionistUI;

namespace LawFirm.UI.Forms
{
    /// <summary>
    /// Serves as a routing factory for role-based dashboards.
    /// Never shown directly; simply instantiates the correct Form subtype.
    /// </summary>
    public static class MainMenuForm
    {
        /// <summary>
        /// Routes the authenticated user to their role-specific dashboard.
        /// Demonstrates Liskov Substitution Principle (LSP) by accepting the base <see cref="UserBL"/>
        /// while operating cleanly across all subtypes.
        /// </summary>
        /// <param name="user">The authenticated user.</param>
        public static void OpenDashboard(UserBL user)
        {
            if (user == null) return;

            Form dashboard;

            switch (user.GetRole())
            {
                case "Admin":
                    dashboard = new AdminDashboardForm();
                    break;
                case "Lawyer":
                    dashboard = new LawyerDashboardForm();
                    break;
                case "Client":
                    dashboard = new ClientDashboardForm();
                    break;
                case "Receptionist":
                    dashboard = new ReceptionistDashboardForm();
                    break;
                default:
                    MessageBox.Show("Unrecognized user role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            dashboard.ShowDialog();
        }
    }
}
