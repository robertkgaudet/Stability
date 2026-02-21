using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_Profile_Time : BaseWebForm
{
	public Guid timesheetUserId = Guid.Empty;
	public string _organizations = string.Empty;
	protected void Page_Load(object sender, EventArgs e)
	{
		timesheetUserId = userId;
		if (!String.IsNullOrEmpty(Request.QueryString["userid"]))
		{
			timesheetUserId = new Guid(Request.QueryString["userid"]);
		}
		LoadTimeSheet();
		ucMemberNavigation.UserId = timesheetUserId.ToString();
		litTitle.Text = GetUserFullName(timesheetUserId) + "'s Timesheet";
		hypTrackTime.NavigateUrl = "/V1/TrackTime.aspx";

		if (!IsPostBack)
		{
			BindOrganizations(); // Populate the organization dropdown list
		}
	}
	private void BindOrganizations()
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var organizations = (from g in dc.UserOrganizations
							 join o in dc.Organizations on g.OrganizationId equals o.OrganizationId
							 where g.UserId == userId && (g.Status == (int)RequestStatus.Approved || g.Status == (int)RequestStatus.Pending)
							 orderby g.IsPrimary descending, o.Name
							 select new
							 {
								 OrganizationName = o.Name,
								 UrlFriendlyTeamName = o.URLFriendlyName,
								 OrganizationId = o.OrganizationId,
								 imgTeam = o.LogoSquare,
								 OwnerId = o.OwnerId,
								 IsPrimary = g.IsPrimary,
								 TeamStatus = g.Status
							 }).Distinct().ToList();

		if (organizations.Count() == 0)
		{
			Response.Redirect("/V1/NonProfit/TeamList.aspx");
		}
		if (organizations.Count() == 1)
		{
			litOrganizations.Visible = false;
		}

		foreach (var organization in organizations)
		{
			_organizations += "<li id=\"" + organization.OrganizationId + "\"><a href=\"#\"><i class=\"fa fa-users text-success\"></i> <b>" + organization.OrganizationName + "</b></a></li>" + Environment.NewLine;
		}
		litOrganizations.Text = _organizations;
	}
	protected void LoadTimeSheet()
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

		// Group TimePunch records by day
		var timePunches = from t in dc.Timesheets
						  where t.UserId == timesheetUserId && !t.IsDeleted && t.TimePunch.HasValue
						  group t by t.TimePunch.Value.Date into grouped
						  orderby grouped.Key descending
						  select new
						  {
							  Date = grouped.Key, // This is the Date property
							  Punches = grouped.Select(p => new
							  {
								  TimesheetId = p.TimesheetId,
								  TimePunch = p.TimePunch.Value,
								  Description = p.Description,
								  TimeZone = p.TimeZone // Include the timezone
							  }).OrderBy(p => p.TimePunch)
						  };

		dlTimesheet.DataSource = timePunches;
		dlTimesheet.DataBind();
	}

	protected void dlTimesheet_ItemDataBound(object sender, DataListItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			var rawTimeFromURL = TimesheetBase.UserTimeHelper.GetLocalTimeRawFromUrl(Request);
			// Bind the date header
			Label lblDate = (Label)e.Item.FindControl("lblDate");
			Label lblTotalTime = (Label)e.Item.FindControl("lblTotalTime");
			DateTime date = (DateTime)DataBinder.Eval(e.Item.DataItem, "Date");
			lblDate.Text = date.ToString("MMMM dd, yyyy");

			// Bind the time punches for the day
			Repeater rptPunches = (Repeater)e.Item.FindControl("rptPunches");
			var punches = DataBinder.Eval(e.Item.DataItem, "Punches");
			rptPunches.DataSource = punches;
			rptPunches.DataBind();

			using (var dc = new CrowdReliefDBDataContext())
			{
				TimesheetBase timesheetBase = new TimesheetBase();
				TimeSpan elapsedTime = timesheetBase.CalculateTotalTimeForDate(dc, timesheetUserId, date, rawTimeFromURL);
				string message = string.Format("Total: {0} hours and {1} minutes.", (int)elapsedTime.TotalHours, elapsedTime.Minutes);
				lblTotalTime.Text = message;
			}
		}
	}

	[System.Web.Services.WebMethod]
	public static object DeleteTimesheet(Guid timesheetId)
	{
		try
		{
			using (var dc = new CrowdReliefDBDataContext())
			{
				var timesheet = dc.Timesheets.FirstOrDefault(t => t.TimesheetId == timesheetId);
				if (timesheet == null)
					return new { success = false, message = "Timesheet not found." };

				timesheet.IsDeleted = true;
				dc.SubmitChanges();
			}
			return new { success = true };
		}
		catch (Exception ex)
		{
			return new { success = false, message = ex.Message };
		}
	}

	[System.Web.Services.WebMethod]
	public static object InsertTimePunch(string description, string timePunchValue, string userTimeZone, string userLocalTimeValue, string timesheetUserId)
	{
		try
		{
			using (var dc = new CrowdReliefDBDataContext())
			{
				Guid userId = new Guid(timesheetUserId);
				DateTime punchDateTime = DateTime.Parse(timePunchValue); // Use the local time for the TimePunch
				DateTime userLocalTime = DateTime.Parse(userLocalTimeValue); // Use the local time for the TimePunch

				// Insert the new time punch
				var newPunch = new Timesheet
				{
					TimesheetId = Guid.NewGuid(),
					UserId = userId,
					TimePunch = punchDateTime,
					TimeIn = punchDateTime,
					TimeOut = punchDateTime,
					CreatedOn = userLocalTime,
					Description = description,
					TimeZone = userTimeZone, // Use the user's timezone
					IsDeleted = false
				};

				dc.Timesheets.InsertOnSubmit(newPunch);
				dc.SubmitChanges();

				return new { success = true };
			}
		}
		catch (Exception ex)
		{
			return new { success = false, message = ex.Message };
		}
	}


	[WebMethod]
	public static object InsertTimePunch(string description, string timePunchValue, string userTimeZone, string userLocalTimeValue, string timesheetUserId, string organizationId)
	{
		try
		{
			using (var dc = new CrowdReliefDBDataContext())
			{
				Guid userId = new Guid(timesheetUserId);
				DateTime punchDateTime = DateTime.Parse(timePunchValue); // Use the local time for the TimePunch
				DateTime userLocalTime = DateTime.Parse(userLocalTimeValue); // Use the local time for the TimePunch

				var timesheet = new Timesheet
				{
					TimesheetId = Guid.NewGuid(),
					OrganizationId = new Guid(organizationId), // Set the organization ID
					UserId = userId,
					TimePunch = punchDateTime,
					TimeIn = punchDateTime,
					TimeOut = punchDateTime,
					CreatedOn = userLocalTime,
					Description = description,
					TimeZone = userTimeZone, // Use the user's timezone
					IsDeleted = false
				};

				dc.Timesheets.InsertOnSubmit(timesheet);
				dc.SubmitChanges();

				return new { success = true };
			}
		}
		catch (Exception ex)
		{
			return new { success = false, message = ex.Message };
		}
	}




	protected void rptPunches_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			Label lblTime = (Label)e.Item.FindControl("lblTime");
			Label lblDescription = (Label)e.Item.FindControl("lblDescription");
			Literal litTimeZone = (Literal)e.Item.FindControl("litTimeZone");

			DateTimeOffset timePunch = (DateTimeOffset)DataBinder.Eval(e.Item.DataItem, "TimePunch");
			string timeZoneId = (string)DataBinder.Eval(e.Item.DataItem, "TimeZone");
			string description = (string)DataBinder.Eval(e.Item.DataItem, "Description");


			//if (!string.IsNullOrEmpty(timeZoneId))
			//{
			//	// Use TimeZoneHelper to map IANA time zone ID to Windows time zone ID
			//	string windowsTimeZoneId = TimeZoneHelper.GetWindowsTimeZoneId(timeZoneId);
			//	if (!string.IsNullOrEmpty(windowsTimeZoneId))
			//	{
			//		TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(windowsTimeZoneId);
			//		timePunch = TimeZoneInfo.ConvertTime(timePunch, timeZoneInfo); // Convert to user's timezone
			//	}
			//}

			//lblTime.Text = timePunch.ToString("hh:mm tt");
			litTimeZone.Text = TimeZoneHelper.GetTimeZoneDisplay(timeZoneId);

			Button btnEdit = (Button)e.Item.FindControl("btnEdit");
			if (btnEdit != null)
			{
				// Ensure description is properly escaped
				string safeDescription = description != null ? HttpUtility.JavaScriptStringEncode(description) : "n/a";

				// Ensure timePunch is properly formatted
				string formattedTimePunch = timePunch.ToString("yyyy-MM-ddTHH:mm");

				// Ensure TimesheetId is not null
				object timesheetId = DataBinder.Eval(e.Item.DataItem, "TimesheetId");
				if (timesheetId == null)
				{
					throw new InvalidOperationException("TimesheetId cannot be null.");
				}

				// Set the onclick attribute with single quotes
				btnEdit.Attributes["onclick"] = string.Format(
					"editTimePunch('{0}', '{1}', '{2}'); return false;",
					formattedTimePunch, // ISO 8601 format for datetime-local input
					safeDescription,    // Use the safe description
					timesheetId         // Pass the TimesheetId
				);
			}
		}
	}

	[System.Web.Services.WebMethod]
	public static void UpdateTimePunch(Guid timesheetId, DateTimeOffset newTime, string newDescription)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			var timesheet = dc.Timesheets.FirstOrDefault(t => t.TimesheetId == timesheetId);
			if (timesheet != null)
			{
				timesheet.TimePunch = newTime;
				timesheet.Description = newDescription;
				dc.SubmitChanges();
			}
		}
	}
}