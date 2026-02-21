using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
public class TimeCalculatorService
{
	public class TimeCalculationResult
	{
		public int NumberOfUsers { get; set; }
		public decimal TotalHours { get; set; }
		public decimal TotalValue { get; set; }
		public int TotalDaysWithEntries { get; set; } // ✅ New property
	}

	public class TimeCalculator
	{
		public static TimeCalculationResult CalculateTimeSummary(Guid organizationEventId)
		{
			var dc = new CrowdReliefDBDataContext();

			var orgEvent = (from oe in dc.OrganizationEvents
							where oe.OrganizationEventId == organizationEventId
							select oe).FirstOrDefault();

			if (orgEvent == null)
			{
				throw new ArgumentException("Invalid OrganizationEventId");
			}

			var hourlyRate = orgEvent.VolunteerHourlyRate;

			// STEP 1: Pull punches with stable sort key (TimesheetId is required!)
			var punches = (from t in dc.Timesheets
						   join uoe in dc.UserOrganizationEvents
							   on t.UserOrganizationEventId equals uoe.UserOrganizationEventId
						   where uoe.OrganizationEventId == organizationEventId &&
								 t.TimePunch.HasValue
						   select new
						   {
							   t.UserOrganizationEventId,
							   PunchDate = t.TimePunch.Value.Date,
							   TimePunch = t.TimePunch.Value,
							   t.TimesheetId // Ensure stable order!
						   }).ToList();

			if (punches.Count == 0)
			{
				return new TimeCalculationResult
				{
					NumberOfUsers = 0,
					TotalHours = 0,
					TotalValue = 0,
					TotalDaysWithEntries = 0
				};
			}

			var uniqueDates = new HashSet<DateTime>();
			var uniqueUsers = new HashSet<Guid>();

			foreach (var p in punches)
			{
				uniqueUsers.Add(p.UserOrganizationEventId.Value); // FIXED
				uniqueDates.Add(p.PunchDate);
			}

			// STEP 2: Reproduce ROW_NUMBER logic with stable sort
			var punchesWithOrder = punches
				.GroupBy(p => new { p.UserOrganizationEventId, p.PunchDate })
				.SelectMany(g =>
					g.OrderBy(p => p.TimePunch)
					 .ThenBy(p => p.TimesheetId) // Tie-breaker for same timestamp
					 .Select((p, index) => new
					 {
						 p.UserOrganizationEventId,
						 p.PunchDate,
						 p.TimePunch,
						 PunchOrder = index + 1
					 })
				).ToList();

			// STEP 3: Pair odd rows with next
			decimal totalMinutes = 0m;

			foreach (var p1 in punchesWithOrder.Where(p => p.PunchOrder % 2 == 1))
			{
				var p2 = punchesWithOrder.FirstOrDefault(p =>
					p.UserOrganizationEventId == p1.UserOrganizationEventId &&
					p.PunchDate == p1.PunchDate &&
					p.PunchOrder == p1.PunchOrder + 1);

				DateTimeOffset timeIn = p1.TimePunch;
				DateTimeOffset endOfDay = p1.PunchDate.AddDays(1).AddSeconds(-1);
				DateTimeOffset timeOut = (p2 == null || p2.TimePunch > endOfDay)
					? endOfDay
					: p2.TimePunch;

				decimal minutes = (decimal)(timeOut - timeIn).TotalMinutes;
				if (minutes > 0)
				{
					totalMinutes += minutes;
				}
			}

			decimal totalHours = totalMinutes / 60m;
			decimal totalValue = totalHours * (hourlyRate ?? 0m);

			return new TimeCalculationResult
			{
				NumberOfUsers = uniqueUsers.Count,
				TotalHours = totalHours,
				TotalValue = totalValue,
				TotalDaysWithEntries = uniqueDates.Count
			};
		}
	}
}


	public class TimesheetBase
{
	public TimeSpan CalculateTotalTimeForDate(CrowdReliefDBDataContext dc, Guid userId, DateTimeOffset date, string localTimeRaw)
	{

		// Get all TimePunch records for the specified date, ordered by TimePunch
		var punchesForDate = dc.Timesheets
			.Where(t => t.UserId == userId && t.TimePunch.HasValue && t.TimePunch.Value.Date == date.Date && !t.IsDeleted)
			.OrderBy(t => t.TimePunch)
			.Select(t => t.TimePunch.Value)
			.ToList();

		TimeSpan totalTracked = TimeSpan.Zero;

		// Iterate through the punches, pairing odd (TimeIn) and even (TimeOut)
		for (int i = 0; i < punchesForDate.Count - 1; i += 2)
		{
			DateTimeOffset timeIn = punchesForDate[i];       // Odd-indexed row (TimeIn)
			DateTimeOffset timeOut = punchesForDate[i + 1];  // Even-indexed row (TimeOut)

			totalTracked += timeOut - timeIn; // Add the duration to the total
		}

		// Handle the case where there is an unmatched TimeIn (odd number of punches)
		if (punchesForDate.Count % 2 != 0)
		{
			//_userLocalTime comes from the browser reload that sends the users time to the server.
			DateTime _userLocalTime = Convert.ToDateTime(localTimeRaw);
			DateTimeOffset lastTimeIn = punchesForDate.Last(); // Last unmatched TimeIn
			totalTracked += _userLocalTime - lastTimeIn; // Add time from last TimeIn to now
		}

		return totalTracked;
	}


	public static class UserTimeHelper
	{

		public static string GetLocalTimeRawFromUrl(HttpRequest request, string paramName = "localTime")
		{
			if (request == null) throw new ArgumentNullException("request");
			// Returns the decoded query value exactly as sent, or null if missing.
			return request.QueryString[paramName];
		}

		// Minimal IANA->Windows mapping for .NET 4.5 when you can't add TimeZoneConverter.
		// Add more as your audience requires.
		private static string GuessWindowsTimeZoneId(string iana)
		{
			switch ((iana ?? "").Trim())
			{
				case "America/Los_Angeles": return "Pacific Standard Time";
				case "America/Denver": return "Mountain Standard Time";
				case "America/Chicago": return "Central Standard Time";
				case "America/New_York": return "Eastern Standard Time";
				case "Europe/London": return "GMT Standard Time";
				case "Europe/Paris": return "Romance Standard Time";
				case "Europe/Berlin": return "W. Europe Standard Time";
				case "Asia/Kolkata": return "India Standard Time";
				case "Asia/Tokyo": return "Tokyo Standard Time";
				case "Australia/Sydney": return "AUS Eastern Standard Time";
				default:
					// If it already looks like a Windows ID, this will work; otherwise it will throw.
					return iana;
			}
		}
	}





	public object UpdateTimesheetOrSlider(
		CrowdReliefDBDataContext dc,
		string timesheetId,
		string userId,
		string organizationId,
		string organizationEventId,
		string timeIn,
		string timeOut,
		int? hours,
		string deploymentDate)
	{
		try
		{
			// Parse deploymentDate
			DateTime deploymentDateParsed = DateTime.Parse(deploymentDate);

			// Handle cases where timeIn is empty or 'NA'
			DateTime timeInDate = string.IsNullOrEmpty(timeIn) || timeIn.Equals("NA", StringComparison.OrdinalIgnoreCase)
				? deploymentDateParsed.AddHours(8) // Default timeIn to 8:00 AM on the deployment date
				: DateTime.Parse(timeIn);

			DateTime timeOutDate;

			// Calculate timeOut based on hours if provided, otherwise use the provided timeOut
			if (hours.HasValue && hours > 0)
			{
				timeOutDate = timeInDate.AddHours(hours.Value);

				// Ensure TimeOut does not exceed midnight
				if (timeOutDate.Date > timeInDate.Date)
				{
					timeOutDate = timeInDate.Date.AddDays(1).AddTicks(-1); // Set to 11:59:59 PM
				}
			}
			else
			{
				timeOutDate = DateTime.Parse(timeOut);

				// Ensure TimeOut does not exceed midnight
				if (timeOutDate.Date > timeInDate.Date)
				{
					timeOutDate = timeInDate.Date.AddDays(1).AddTicks(-1); // Set to 11:59:59 PM
				}
			}

			// Validate that TimeOut is not before TimeIn
			if (timeOutDate < timeInDate)
			{
				return new { success = false, message = "TimeOut cannot be before TimeIn." };
			}

			Guid? orgEventId = string.IsNullOrEmpty(organizationEventId) ? (Guid?)null : new Guid(organizationEventId);

			// Check if a record exists for this user and deploymentDate
			var query = dc.Timesheets
				.Where(ts => ts.UserId == new Guid(userId)
						  && ts.OrganizationId == new Guid(organizationId)
						  && ts.TimeIn.Date == deploymentDateParsed.Date);

			if (orgEventId.HasValue)
			{
				query = query.Where(ts => ts.OrganizationEventId == orgEventId.Value);
			}

			var existingTimesheet = query.SingleOrDefault();

			if (existingTimesheet != null)
			{
				// Update the existing record with the new TimeOut
				existingTimesheet.TimeIn = timeInDate; // Ensure timeIn is updated as well
				existingTimesheet.TimeOut = timeOutDate;

				// Update organizationEventId only if a value is provided
				if (!string.IsNullOrEmpty(organizationEventId))
				{
					existingTimesheet.OrganizationEventId = new Guid(organizationEventId);
				}

				dc.SubmitChanges();

				return new { success = true, message = "Existing record updated with new TimeOut." };
			}
			else
			{
				// Create a new timesheet record
				Timesheet newTimesheet = new Timesheet
				{
					TimesheetId = Guid.NewGuid(),
					UserId = new Guid(userId),
					TimeIn = timeInDate,
					TimeOut = timeOutDate,
					CreatedOn = DateTime.Now,
					OrganizationId = new Guid(organizationId)
				};

				// Set organizationEventId only if a value is provided
				if (!string.IsNullOrEmpty(organizationEventId))
				{
					newTimesheet.OrganizationEventId = new Guid(organizationEventId);
				}

				dc.Timesheets.InsertOnSubmit(newTimesheet);
				dc.SubmitChanges();

				return new { success = true, message = "New timesheet record created." };
			}
		}
		catch (Exception ex)
		{
			// Log the exception as needed
			return new { success = false, message = ex.Message };
		}
	}
}