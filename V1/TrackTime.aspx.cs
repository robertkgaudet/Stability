using Microsoft.SqlServer.Server;
using Newtonsoft.Json.Linq;
using Stability;
using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Twilio.TwiML.Voice;

public partial class V1_TrackTime : BaseWebForm
{
	// Toggle: set this to true if you want ONLY videos
	private bool UseVideosOnly = false;
	public string _deployments = string.Empty;
	public string _organizations = string.Empty;

	private static readonly string[] AllowedImageExts = { ".png", ".jpg", ".jpeg" };
	private static readonly string[] AllowedVideoExts = { ".mp4" };
	public string profilePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["profilePhotoFolder"].ToString();
	
	//NEW TIMEPUNCH METHOD
	protected void Page_Load(object sender, EventArgs e)
	{
		// Dim buttons if anonymous (C# 5.0-friendly checks)
		bool isAuthed = (User != null && User.Identity != null && User.Identity.IsAuthenticated);

		if (!IsPostBack && isAuthed)
		{
			var rawTimeFromURL = TimesheetBase.UserTimeHelper.GetLocalTimeRawFromUrl(Request);

			divTimeTracking.Visible = true;
			btnSwitch.Visible = true;
			// Find controls inside LoginView
			var avatar = loginView.FindControl("UserAvatar") as Image;
			var hypUsername = loginView.FindControl("hypUsername") as HyperLink;

			if (avatar != null)
			{
				string photoUrl = GetProfilePhoto(userId.ToString());
				avatar.ImageUrl = ResolveUrl(photoUrl);
			}

			hypUsername.Text = GetUserFullName(userId.ToString()); // or your friendly display name

			BindOrganizations();
			BindDeployments();

			DateTimeOffset? timeIn;
			string organizationName, deploymentName, positionName;
			Guid organizationId;
			string message;
			using (var dc = new CrowdReliefDBDataContext())
			{
				DateTimeOffset today = DateTimeOffset.Now; // Today's date
				TimesheetBase timesheetBase = new TimesheetBase();
				TimeSpan elapsedTime = timesheetBase.CalculateTotalTimeForDate(dc, userId, today, rawTimeFromURL);
				message = string.Format("Time tracked today: {0} hours and {1} minutes.", (int)elapsedTime.TotalHours, elapsedTime.Minutes);
				lblTotalTimeTracked.Text = message;
			}
			
			DisplayTodaysTimePunches();

			if (HasOpenTimesheetForToday(out timeIn, out organizationName, out organizationId, out deploymentName, out positionName))
			{
				// Show the time-in info div
				divTimeInInfo.Visible = true;
				divEndTimeTracking.Visible = true;
				divTimeTracking.Visible = false;
				btnSwitch.Visible = false;

				if(organizationId != null)
				{
					hidOrganizationId.Value = organizationId.ToString();
				}

				// Populate the TimeIn and elapsed time
				if (timeIn.HasValue)
				{
					lblTimeIn.Text = timeIn.Value.ToString("f"); // Format: Full date/time
					lblElapsedTime.Text = message;
				}

				// Populate organization name
				lblOrganizationName.Text = organizationName;

				// Populate deployment and position if available
				if (!string.IsNullOrEmpty(deploymentName))
				{
					lblDeploymentName.Text = string.Format("<i class='fa fa-street-view text-success'></i> {0}", deploymentName);
					phDeploymentInfo.Visible = true;
				}
				else
				{
					phDeploymentInfo.Visible = false;
				}

				if (!string.IsNullOrEmpty(positionName))
				{
					lblPositionName.Text = string.Format("<i class='fa fa-briefcase text-warning'></i> {0}", positionName);
					phPositionInfo.Visible = true;
				}
				else
				{
					phPositionInfo.Visible = false;
				}
			}
			else
			{
				// Show the time tracking div
				divTimeInInfo.Visible = false;
				divEndTimeTracking.Visible = false;
				divTimeTracking.Visible = true;
				btnSwitch.Visible = true;
			}

			string virtualFolder = "~/V1/Images/AIRandomized";
			string physicalFolder = Server.MapPath(virtualFolder);

			if (Directory.Exists(physicalFolder))
			{
				var files = Directory.GetFiles(physicalFolder)
					.Where(f =>
					{
						string ext = Path.GetExtension(f).ToLowerInvariant();
						return AllowedImageExts.Contains(ext) || AllowedVideoExts.Contains(ext);
					})
					.ToList();

				if (files.Any())
				{
					var rand = new Random(unchecked((int)DateTime.Now.Ticks));
					string chosenPath = files[rand.Next(files.Count)];
					string ext = Path.GetExtension(chosenPath).ToLowerInvariant();

					if (AllowedVideoExts.Contains(ext))
					{
						string videoUrl = ResolveUrl(virtualFolder + "/" + Path.GetFileName(chosenPath));
						string videoHtml =
							"<video class=\"bg-video\" autoplay muted loop playsinline preload=\"auto\">" +
								"<source src=\"" + videoUrl + "\" type=\"video/mp4\">" +
							"</video>";
						BgMedia.Controls.Clear();
						BgMedia.Controls.Add(new LiteralControl(videoHtml));
					}
					else
					{
						string imageUrl = ResolveUrl(virtualFolder + "/" + Path.GetFileName(chosenPath));
						string styleHtml =
							"<style>body { background-image: url('" + imageUrl + "'); }</style>";
						BgMedia.Controls.Clear();
						BgMedia.Controls.Add(new LiteralControl(styleHtml));
					}
				}
			}
		}
	}


	private void BindDeployments()
	{
		using (var dc = new CrowdReliefDBDataContext()) // Replace with your actual LINQ-to-SQL context
		{
			var orgUser = (from o in dc.Organizations
						   join uo in dc.UserOrganizations on o.OrganizationId equals uo.OrganizationId
						   where uo.UserId == userId &&
								 (uo.Status == (int)RequestStatus.Approved 
								 || uo.Status == (int)RequestStatus.Pending)
						   orderby uo.IsPrimary, o.CreatedOn descending
						   select new { o.Name, o.OrganizationId }).Take(1).SingleOrDefault();

			if (orgUser != null)
			{
				//Disaster AID's deployments are not showing for DAVE.
				var deployments = (from oe in dc.OrganizationEvents
								   join uo in dc.UserOrganizations on oe.OrganizationId equals uo.OrganizationId
								   join ev in dc.Events on oe.EventId equals ev.EventId
								   join o in dc.Organizations on oe.OrganizationId equals o.OrganizationId
								   where	uo.UserId == userId		//User is a team member
											//&& uo.IsEnabled == true //Enabled for the user and org.
											&& oe.IsActive == true  //Event is active.
											&& ev.IsActive == true	//Portal is active.
								   group oe by new { oe.OrganizationEventId, oe.CampaignName, oe.CreatedOn, o.Name, o.OrganizationId } into grouped
								   orderby grouped.Key.CreatedOn descending
								   select new
								   {
									   grouped.Key.OrganizationEventId,
									   grouped.Key.CampaignName,
									   grouped.Key.Name,
									   grouped.Key.OrganizationId
								   }).ToList();

				litTimeMessage.Visible = true;
				if (deployments.Count > 0)
				{
					divDeployment.Visible = true;
					litTimeMessage.Visible = false;
				}
				else
				{
					divDeployment.Visible = true;
				}

				foreach (var deployment in deployments)
				{
					_deployments += string.Format(
						"<li id=\"{0}\" data-organization-id=\"{1}\"><a href=\"#\">" +
						"<i class=\"fa fa-street-view text-success\"></i> <b>{2}</b><br /> ({3})</a></li>{4}",
						deployment.OrganizationEventId,
						deployment.OrganizationId,
						deployment.CampaignName,
						deployment.Name,
						Environment.NewLine
					);
				}
				litDeployments.Text = _deployments;
			}
		}
	}

	[System.Web.Services.WebMethod]
	public static List<DropdownItem> GetPositions(Guid? deploymentId)
	{
		using (var dc = new CrowdReliefDBDataContext()) // Replace with your actual DataContext name
		{
			if (deploymentId.HasValue)
			{
				// Query the positions for the selected deployment
				var positions = (from openPosition in dc.OpenPositions
								 join position in dc.Positions
								 on openPosition.PositionId equals position.PositionId
								 where openPosition.OrganizationEventId == deploymentId.Value
								 orderby position.Name
								 select new
								 {
									 Id = openPosition.OrganizationEventPositionId.ToString(),
									 Text = position.Name
								 })
								 .GroupBy(p => p.Text) // Group by position name
								 .Select(g => g.First()) // Select the first record from each group
								 .Select(p => new DropdownItem
								 {
									 Id = p.Id,
									 Text = p.Text
								 })
								 .ToList();

				return positions;
			}
		}

		// Return an empty list if no deploymentId is provided
		return new List<DropdownItem>();
	}

	// Helper class to represent dropdown items
	public class DropdownItem
	{
		public string Id { get; set; }
		public string Text { get; set; }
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
		//if (organizations.Count() == 1)
		//{
		//	litOrganizations.Visible = false;
		//}

		foreach (var organization in organizations)
		{
			_organizations += "<li id=\"" + organization.OrganizationId + "\"><a href=\"#\"><i class=\"fa fa-users text-success\"></i> <b>" + organization.OrganizationName + "</b></a></li>" + Environment.NewLine;
		}
		litOrganizations.Text = _organizations;
	}

	//UPDATED WITH TIMEPUNCH
	private bool HasOpenTimesheetForToday(out DateTimeOffset? timeIn, out string organizationName, out Guid organizationId, out string deploymentName, out string positionName)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			var punchesForToday = dc.Timesheets
				.Where(t => t.UserId == userId && t.TimePunch.Value.Date == DateTimeOffset.Now.Date && !t.IsDeleted)
				.OrderByDescending(t => t.TimePunch)
				.ToList();

			//Determines if there are any punches AND if the count for the day is odd meaning they are either on the clock or forogt to punch out.
			if (punchesForToday.Any() && punchesForToday.Count % 2 != 0)
			{
				timeIn = punchesForToday.First().TimePunch;

				// Fetch organization, deployment, and position names as before
				organizationName = dc.Organizations
					.Where(o => o.OrganizationId == punchesForToday.First().OrganizationId)
					.Select(o => o.Name)
					.FirstOrDefault();

				organizationId = dc.Organizations
					.Where(o => o.OrganizationId == punchesForToday.First().OrganizationId)
					.Select(o => o.OrganizationId)
					.FirstOrDefault();

				deploymentName = dc.OrganizationEvents
					.Where(e => e.OrganizationEventId == punchesForToday.First().OrganizationEventId)
					.Select(e => e.CampaignName)
					.FirstOrDefault();

				positionName = (from p in dc.Positions
								join oep in dc.OpenPositions
								on p.PositionId equals oep.PositionId
								where oep.OrganizationEventPositionId == punchesForToday.First().OrganizationEventPositionId
								select p.Name)
								.FirstOrDefault();

				return true;
			}
		}

		timeIn = null;
		organizationName = null;
		organizationId = Guid.Empty;
		deploymentName = null;
		positionName = null;
		return false;
	}

	private string GetUserFullName(string userId)
	{
		using (var db = new CrowdReliefDBDataContext()) // replace with your LINQ-to-SQL context
		{
			var profile = (from p in db.Profiles
						   where p.UserId == new Guid(userId)
						   select new { p.Firstname, p.Lastname })
						   .FirstOrDefault();

			if (profile != null)
			{
				return (profile.Firstname + " " + profile.Lastname).Trim();
			}
		}

		return userId; // fallback if no profile record
	}

	private string GetProfilePhoto(string userId)
	{
		string result = profilePhotoFolder + "profilepicture.png";
		using (var db = new CrowdReliefDBDataContext()) // replace with your actual LINQ-to-SQL context
		{
			//Get profile photo
			var profilePhoto = (from ph in db.Photos
								join pr in db.ProfilePhotos on ph.PhotoId equals pr.PhotoId
								where pr.UserId == new Guid(userId)
								orderby ph.CreatedOn descending
								select new { ph.FilenameCropped }).FirstOrDefault();

			if (profilePhoto != null)
			{
				result = profilePhotoFolder + profilePhoto.FilenameCropped;
			}

			// fallback to default
			return result;
		}
	}

	protected void btnLogNonDeployedTime_Click(object sender, EventArgs e)
	{
		// Handle the logic for logging non-deployed time
		string organizationId = hidOrganizationId.Value;
		string userTimeZone = hidUserTimeZone.Value; // Get the timezone from the hidden field
		string localTime = hidLocalTime.Value; // Get the local time from the hidden field
		DateTime timePunchLocalTime = DateTime.Parse(localTime); // Parse the local time

		if (string.IsNullOrEmpty(organizationId))
		{
			// Handle error: organizationId is required
			ClientScript.RegisterStartupScript(this.GetType(), "Error", "alert('Please select an organization.');", true);
			return;
		}

		using (var dc = new CrowdReliefDBDataContext()) // Replace with your actual DataContext name
		{
			var timesheet = new Timesheet
			{
				TimesheetId = Guid.NewGuid(),
				UserId = userId, // Assuming `userId` is available from the base class
				OrganizationId = new Guid(organizationId),
				TimeIn = timePunchLocalTime, // Set the current time as TimeIn
				TimePunch = timePunchLocalTime,
				CreatedOn = timePunchLocalTime,
				Error = false,
				IsDeleted = false,
				TimeZone = userTimeZone // Save the timezone
			};

			dc.Timesheets.InsertOnSubmit(timesheet);
			dc.SubmitChanges();
		}

		// Example: Refresh the page or perform other actions
		Response.Redirect(Request.RawUrl);
	}
	private void DisplayTodaysTimePunches()
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			// Get all TimePunch records for today, ordered by TimePunch
			var punchesForToday = dc.Timesheets
				.Where(t => t.UserId == userId && t.TimePunch.Value.Date == DateTimeOffset.Now.Date && !t.IsDeleted)
				.OrderBy(t => t.TimePunch)
				.Select(t => t.TimePunch.Value)
				.ToList();

			// Format each TimePunch as "h:mm tt" (no leading zeros) and join with commas
			string formattedPunches = string.Join(", ", punchesForToday.Select(p => p.ToString("h:mm tt")));

			// Assign the formatted string to the lblTimePunches control
			lblTimePunches.Text = "<br>Today's Time Punches: " + formattedPunches;
		}
	}
	protected void btnLogDeployedTime_Click(object sender, EventArgs e)
	{
		// Handle the logic for logging deployed time
		string deploymentId = hidDeploymentId.Value;
		string deploymentPositionId = hidDeploymentPositionId.Value;
		string organizationId = hidOrganizationId.Value;
		string userTimeZone = hidUserTimeZone.Value; // Get the timezone from the hidden field
		string localTime = hidLocalTime.Value; // Get the local time from the hidden field
		DateTime timePunchLocalTime = DateTime.Parse(localTime); // Parse the local time

		if (string.IsNullOrEmpty(organizationId))
		{
			// Handle error: organizationId is required
			ClientScript.RegisterStartupScript(this.GetType(), "Error", "alert('Please select an organization.');", true);
			return;
		}

		using (var dc = new CrowdReliefDBDataContext()) // Replace with your actual DataContext name
		{
			DateTime legacyTimeInOut = DateTime.Now;
			var timesheet = new Timesheet
			{
				TimesheetId = Guid.NewGuid(),
				UserId = userId, // Assuming `userId` is available from the base class
				OrganizationId = new Guid(organizationId),
				OrganizationEventId = string.IsNullOrEmpty(deploymentId) ? (Guid?)null : new Guid(deploymentId),
				OrganizationEventPositionId = string.IsNullOrEmpty(deploymentPositionId) ? (Guid?)null : new Guid(deploymentPositionId),
				TimeIn = timePunchLocalTime, // Set the current time as TimeIn
				TimePunch = timePunchLocalTime,
				CreatedOn = DateTime.Now,
				Error = false,
				IsDeleted = false,
				TimeZone = userTimeZone // Save the timezone
			};

			dc.Timesheets.InsertOnSubmit(timesheet);
			dc.SubmitChanges();
		}

		// Example: Refresh the page or perform other actions
		Response.Redirect(Request.RawUrl);
	}

	//NEW TIMEPUNCH METHOD
	protected void btnEndTimeTracking_Click(object sender, EventArgs e)
	{
		string description = txtWorkDescription.Value;
		string userTimeZone = hidUserTimeZone.Value; // Get the timezone from the hidden field
		string localTime = hidLocalTime.Value; // Get the local time from the hidden field
		string organizationId = hidOrganizationId.Value;
		DateTime timePunchLocalTime = DateTime.Parse(localTime); // Parse the local time

		using (var dc = new CrowdReliefDBDataContext())
		{
			// Insert a new timepunch record for the current event
			var timesheet = new Timesheet
			{
				TimesheetId = Guid.NewGuid(),
				UserId = userId,
				TimeIn = timePunchLocalTime,
				OrganizationId = new Guid(organizationId),
				TimeOut = timePunchLocalTime,
				CreatedOn = timePunchLocalTime,
				TimePunch = timePunchLocalTime,
				Description = description,
				IsDeleted = false,
				TimeZone = userTimeZone // Save the timezone
			};

			dc.Timesheets.InsertOnSubmit(timesheet);
			dc.SubmitChanges();

		}

		// Refresh the page
		Response.Redirect(Request.RawUrl);
	}
}
