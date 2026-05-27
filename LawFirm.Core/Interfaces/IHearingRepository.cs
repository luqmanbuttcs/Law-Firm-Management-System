using System;
using System.Collections.Generic;
using LawFirm.Core.BL;

namespace LawFirm.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for hearing-specific operations in the Data Access layer.
    /// </summary>
    /// <remarks>
    /// ISP: Contains only hearing methods — no case management methods.
    /// </remarks>
    public interface IHearingRepository
    {
        /// <summary>
        /// Schedules a new hearing for a case.
        /// </summary>
        bool ScheduleHearing(HearingBL h);

        /// <summary>
        /// Retrieves all hearings for a specific case, ordered by date.
        /// </summary>
        List<HearingBL> GetHearingsByCase(int caseID);

        /// <summary>
        /// Retrieves all upcoming hearings (date >= now) across all cases.
        /// </summary>
        List<HearingBL> GetUpcomingHearings();

        /// <summary>
        /// Updates an existing hearing's date, location, and notes.
        /// </summary>
        bool UpdateHearing(HearingBL h);

        /// <summary>
        /// Records the outcome of a completed hearing.
        /// </summary>
        bool RecordOutcome(int hearingID, string outcome);

        /// <summary>
        /// Deletes a hearing record.
        /// </summary>
        bool DeleteHearing(int hearingID);
    }
}
