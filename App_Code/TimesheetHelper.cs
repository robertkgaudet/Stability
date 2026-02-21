
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Reusable helper for timesheet calculations and DTOs matching the repeater bindings in TimesheetEdit.aspx.
/// Uses the TimePunch column exclusively (one row per punch).
/// </summary>
public static class TimesheetHelper
{
    /// <summary>
    /// Simple summary DTO returned by GetEventUserTimeSummaries.
    /// </summary>
    public class UserTimeSummary
    {
        public Guid UserId { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        /// <summary>Sum of recorded hours for the event (rounded to 2 decimals).</summary>
        public double TotalTimeHours { get; set; }
    }

    // Modified TimePeriod DTO — kept compatibility with existing markup while
    // adding explicit start/end punch IDs and a marker for synthetic timeouts.
    public class TimePeriodDto
    {
        // start-punch TimesheetId (the ID used by update/delete UI actions today).
        public Guid TimesheetId { get; set; }

        // If the interval was formed by pairing two punches, EndTimesheetId contains the second punch row id.
        // If null, the TimeOut was synthesized (odd/last punch).
        public Guid? EndTimesheetId { get; set; }

        // Include the user id so inner repeater markup can Eval("UserId")
        public Guid UserId { get; set; }

        // Derived from the start punch's TimePunch.
        public DateTime TimeIn { get; set; }

        // Derived from the end punch's TimePunch or a synthetic value (start + 8h capped at midnight).
        public DateTime TimeOut { get; set; }

        // True when TimeOut was synthesized (not coming from a second TimePunch row).
        public bool IsSyntheticEnd { get; set; }

        public string TimeInFormatted { get { return TimeIn.ToString("M/d/yyyy h:mm tt"); } }

        // Include a note when the end is synthetic so the UI can show "Pending" or "Synthetic" if desired.
        public string TimeOutDisplay
        {
            get
            {
                if (IsSyntheticEnd)
                    return TimeOut.ToString("M/d/yyyy h:mm tt") + " (synthetic)";
                return TimeOut.ToString("M/d/yyyy h:mm tt");
            }
        }

        // Aggregate approval state for the interval (you can compute from both punches).
        public bool IsApproved { get; set; }

        // Aggregated description from one or both punches.
        public string Description { get; set; }
    }

    /// <summary>
    /// DTO shaped for the outer repeater: FullName, Email, PhoneNumber, Description, TotalTime, IsTotalTimeRed, UserId and TimePeriods.
    /// </summary>
	public class TeamMemberDto
	{
		public Guid OrganizationEventId { get; set; } // NEW: used to build unique IDs per deployment + user
		public string FullName { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string Description { get; set; }
		public bool IsTotalTimeRed { get; set; }
		public double TotalTime { get; set; } // hours
		public Guid UserId { get; set; }
		public bool IsApproved { get; set; }
		public List<TimePeriodDto> TimePeriods { get; set; }
	}

    public static List<UserTimeSummary> GetEventUserTimeSummaries(Guid organizationEventId)
    {
        using (var dc = new CrowdReliefDBDataContext())
        {
            var claimedUserIds = dc.ClaimedPositions
                                   .Where(cp => cp.OrganizationEventId == (Guid?)organizationEventId)
                                   .Select(cp => cp.UserId);

            var timesheetQuery = dc.Timesheets
                                   .Where(ts => ts.OrganizationEventId == (Guid?)organizationEventId && ts.IsDeleted == false && ts.TimePunch != null);

            var timesheetUserIds = timesheetQuery.Select(ts => ts.UserId);
            var allUserIds = claimedUserIds.Concat(timesheetUserIds).Distinct().ToList();

            if (!allUserIds.Any())
                return new List<UserTimeSummary>();

            var profiles = dc.Profiles
                             .Where(p => allUserIds.Contains(p.UserId))
                             .ToDictionary(p => p.UserId, p => p);

            // bring relevant punch rows into memory and order by TimePunch
            var punchRows = timesheetQuery
                            .Where(ts => allUserIds.Contains(ts.UserId))
                            .OrderBy(ts => ts.TimePunch)
                            .ToList();

            var results = new List<UserTimeSummary>(allUserIds.Count);

            foreach (var uid in allUserIds)
            {
                Profile prof = null;
                profiles.TryGetValue(uid, out prof);

                var userPunches = punchRows.Where(t => t.UserId == uid).OrderBy(t => t.TimePunch).ToList();

                double totalHours = 0.0;

                if (userPunches.Any())
                {
                    // group by local date of the punch
                    var byDate = userPunches.GroupBy(p => p.TimePunch.Value.Date);

                    foreach (var dayGroup in byDate)
                    {
                        var punches = dayGroup.OrderBy(p => p.TimePunch).ToList();
                        int i = 0;
                        while (i < punches.Count)
                        {
                            var startPunch = punches[i];
                            DateTime start = startPunch.TimePunch.Value.DateTime;
                            DateTime end;

                            if (i + 1 < punches.Count)
                            {
                                // pair with next punch
                                var endPunch = punches[i + 1];
                                end = endPunch.TimePunch.Value.DateTime;
                                i += 2;
                            }
                            else
                            {
                                // odd last punch -> synthetic end
                                var proposed = start.AddHours(8);
                                var midnight = start.Date.AddDays(1).AddTicks(-1);
                                end = proposed <= midnight ? proposed : midnight;
                                i++;
                            }

                            if (end > start)
                                totalHours += (end - start).TotalHours;
                        }
                    }
                }

                totalHours = Math.Round(totalHours, 2);

                results.Add(new UserTimeSummary
                {
                    UserId = uid,
                    Firstname = prof != null ? prof.Firstname : string.Empty,
                    Lastname = prof != null ? prof.Lastname : string.Empty,
                    TotalTimeHours = totalHours
                });
            }

            return results;
        }
    }

    /// <summary>
    /// Returns objects shaped to bind directly to the repeater used in TimesheetEdit.aspx.
    /// Uses TimePunch pairing (one row per punch) to produce TimePeriods.
    /// </summary>
    public static List<TeamMemberDto> GetEventTeamMembers(Guid organizationEventId)
    {
        using (var dc = new CrowdReliefDBDataContext())
        {
            var claimedUserIds = dc.ClaimedPositions
                                   .Where(cp => cp.OrganizationEventId == (Guid?)organizationEventId)
                                   .Select(cp => cp.UserId);

            var timesheetQuery = dc.Timesheets
                                   .Where(ts => ts.OrganizationEventId == (Guid?)organizationEventId && ts.IsDeleted == false && ts.TimePunch != null);

            var timesheetUserIds = timesheetQuery.Select(ts => ts.UserId);
            var allUserIds = claimedUserIds.Concat(timesheetUserIds).Distinct().ToList();

            if (!allUserIds.Any())
                return new List<TeamMemberDto>();

            var profiles = dc.Profiles
                             .Where(p => allUserIds.Contains(p.UserId))
                             .ToDictionary(p => p.UserId, p => p);

            var memberships = dc.aspnet_Memberships
                                .Where(m => allUserIds.Contains(m.UserId))
                                .ToDictionary(m => m.UserId, m => m);

            var punchRows = timesheetQuery
                            .Where(ts => allUserIds.Contains(ts.UserId))
                            .OrderBy(ts => ts.TimePunch)
                            .ToList();

            var results = new List<TeamMemberDto>(allUserIds.Count);

            foreach (var uid in allUserIds)
            {
                Profile prof = null;
                profiles.TryGetValue(uid, out prof);

                aspnet_Membership membership = null;
                memberships.TryGetValue(uid, out membership);

                var userPunches = punchRows.Where(t => t.UserId == uid).OrderBy(t => t.TimePunch).ToList();

                // build paired periods from punches
                var periods = new List<TimePeriodDto>();
                double totalHours = 0.0;
                if (userPunches.Any())
                {
                    var groupedByDate = userPunches.GroupBy(p => p.TimePunch.Value.Date);
                    foreach (var dayGroup in groupedByDate)
                    {
                        var punches = dayGroup.OrderBy(p => p.TimePunch).ToList();
                        int i = 0;
                        while (i < punches.Count)
                        {
                            var startPunch = punches[i];
                            DateTime start = startPunch.TimePunch.Value.DateTime;
                            DateTime end;
                            Guid startId = startPunch.TimesheetId;
                            Guid? endId = null;
                            bool approved = startPunch.IsApproved.HasValue && startPunch.IsApproved.Value;
                            string desc = startPunch.Description;

                            if (i + 1 < punches.Count)
                            {
                                var endPunch = punches[i + 1];
                                end = endPunch.TimePunch.Value.DateTime;
                                endId = endPunch.TimesheetId;
                                // aggregate approval/description
                                approved = approved || (endPunch.IsApproved.HasValue && endPunch.IsApproved.Value);
                                if (!string.IsNullOrEmpty(endPunch.Description))
                                    desc = string.IsNullOrEmpty(desc) ? endPunch.Description : desc + "; " + endPunch.Description;
                                i += 2;
                            }
                            else
                            {
                                var proposed = start.AddHours(8);
                                var midnight = start.Date.AddDays(1).AddTicks(-1);
                                end = proposed <= midnight ? proposed : midnight;
                                i++;
                            }

                            if (end > start)
                                totalHours += (end - start).TotalHours;

                            periods.Add(new TimePeriodDto
                            {
                                TimesheetId = startId,
                                EndTimesheetId = endId,
                                UserId = uid,                    // <-- set user id here so markup can Eval("UserId")
                                TimeIn = start,
                                TimeOut = end,
                                IsSyntheticEnd = endId == null,
                                IsApproved = approved,
                                Description = desc
                            });
                        }
                    }
                }

                totalHours = Math.Round(totalHours, 2);
                bool isTotalRed = (totalHours > 8.0) || (Math.Abs(totalHours) < 0.0001);
                bool overallApproved = periods.Any(p => p.IsApproved);
                var descriptions = periods.Select(p => p.Description).Where(d => !string.IsNullOrEmpty(d)).Distinct().ToList();
                string description = descriptions.Any() ? string.Join("; ", descriptions) : string.Empty;

				results.Add(new TeamMemberDto
				{
					OrganizationEventId = organizationEventId, // NEW: set the parent event id
					UserId = uid,
					FullName = prof != null ? (prof.Firstname + " " + prof.Lastname).Trim() : string.Empty,
					Email = membership != null ? membership.Email : string.Empty,
					PhoneNumber = prof != null ? prof.PhoneNumber : string.Empty,
					Description = description,
					TimePeriods = periods,
					TotalTime = totalHours,
					IsTotalTimeRed = isTotalRed,
					IsApproved = overallApproved
				});
            }

            return results.OrderBy(r => r.FullName).ToList();
        }
    }
}