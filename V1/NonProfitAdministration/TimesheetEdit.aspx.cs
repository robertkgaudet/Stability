using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

[System.Web.Script.Services.ScriptService]
public partial class V1_NonProfitAdministration_TimesheetEdit : BaseWebForm
{
	public string _logo;
	public string _teamName;
	public string _teamSquareLogo;
	public string _teamDescription;
	public string _pageName;
	public string _organizationId;
	public string _nonProfitDropDown;
	public string _coverImage;
	public string organizationId = string.Empty;
    public bool isOwner = false;
	public string preselectedStates = string.Empty;
	public string preselectedCounties = string.Empty;
	protected void Page_Load(object sender, EventArgs e)
	{
		if(!IsPostBack)
		{
			ucTeamFooter.PageName = "timesheets";
			ucTeamHeader.PageName = "Timesheets";

			#region HEADER PROPERTIES
			////////////////////////
			//BEGIN HEADER PROPERTIES
			////////////////////////

			organizationId = Request.QueryString["organizationId"];
			string causePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["causePhotoFolder"].ToString();
			_coverImage = causePhotoFolder + "businesscoverimage.png";

			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
			var organization = (from o in dc.Organizations
								where o.OrganizationId == new Guid(organizationId)
								select new { o.Name, o.LogoSquare, o.RespondToTickets, o.HideTeamList, o.Description, o.Logo, o.CoverImage, o.URLFriendlyName,o.EnableTeamMemberVerification }).SingleOrDefault();

			string squareLogo = "/V1/Images/Logo-Placeholder.png";
			if (organization != null)
			{
				if (!string.IsNullOrEmpty(organization.CoverImage ))
				{
					_coverImage = causePhotoFolder + organization.CoverImage;
				}

				ucTeamHeader.CoverImage = _coverImage;
				ucTeamHeader.TeamDescription = organization.Description;
				ucTeamHeader._teamTitle = organization.Name;

				if (!string.IsNullOrEmpty(organization.LogoSquare))
				{
					string virtualPath_square = "/site/Images/Logos/" + organization.LogoSquare;
					string physicalPath_square = Server.MapPath(virtualPath_square);

					if (System.IO.File.Exists(physicalPath_square))
					{
						squareLogo = virtualPath_square;
					}
				}

				Master.PageTitle = organization.Name + " Programs on Stability";
				Master.PageDescription = organization.Description;
				Master.FbDescription = organization.Description;
				Master.FbImage = _coverImage;
				Master.FbSite_name = organization.Name + " Programs on Stability";
				ucTeamHeader.URLFriendlyPageName = organization.URLFriendlyName;
			}

			ucTeamFooter.TeamName = organization.Name;
			ucTeamFooter.OrganizationId = organizationId;
			ucTeamHeader.OrganizationId = organizationId;
			ucTeamHeader.TeamLogo = squareLogo;
			Master.FbImageType = "image/jpg";
			Master.FbURL = Request.Url.AbsoluteUri;

			//ucTeamHeader.Logo = logo;
			//ucTeamHeader.OrganizationId = organizationId;
			//ucTeamHeader.PageName = "Programs";
			//ucTeamHeader.TeamDescription = organization.Description;
			//ucTeamHeader.TeamName = organization.Name;
			//ucTeamHeader.TeamSquareLogo = squareLogo;
			if (User.Identity.IsAuthenticated == true)
			{
				var userOrganizationOwner = (from uo in dc.UserOrganizations
											 join o in dc.Organizations on uo.OrganizationId equals o.OrganizationId
											 where o.OwnerId == new Guid(Membership.GetUser().ProviderUserKey.ToString()) && (uo.Status== (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
											 && uo.OrganizationId == new Guid(organizationId)
											 select o).Take(1).SingleOrDefault();

				if (userOrganizationOwner != null)
				{
					if ((userOrganizationOwner.OwnerId != userId))
					{
						isOwner = true;
					}
				}
			}

			////////////////////////
			//END HEADER PROPERTIES
			////////////////////////
			#endregion

			BindDeployments();
		}
	}

	[WebMethod]
	public static object DeleteTimesheet(string timesheetId)
	{
		try
		{
			// Example: Update your DB to set isdeleted = true for the given timesheetId
			using (var dc = new CrowdReliefDBDataContext())
			{
				var ts = dc.Timesheets.FirstOrDefault(t => t.TimesheetId == new Guid(timesheetId));
				if (ts == null)
					return new { success = false, message = "Timesheet not found." };

				ts.IsDeleted = true;
				dc.SubmitChanges();
			}
			return new { success = true };
		}
		catch (Exception ex)
		{
			return new { success = false, message = ex.Message };
		}
	}

	[WebMethod]
	public static object ApproveTimesheet(string timesheetId)
	{
		try
		{
			using (var dc = new CrowdReliefDBDataContext())
			{
				var timesheet = dc.Timesheets.FirstOrDefault(t => t.TimesheetId == new Guid(timesheetId));
				if (timesheet == null)
					return new { success = false, message = "Timesheet not found." };

				// Update the timesheet record
				timesheet.IsApproved = true;
				timesheet.ApprovedBy = (Guid)Membership.GetUser(HttpContext.Current.User.Identity.Name).ProviderUserKey; // Replace with your method to get the signed-in user's GUID
				timesheet.ApprovedOn = DateTime.Now;

				dc.SubmitChanges();
			}

			return new { success = true };
		}
		catch (Exception ex)
		{
			return new { success = false, message = ex.Message };
		}
	}



	[WebMethod]
	public static List<object> SearchUsers(string searchTerm, string organizationId)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			return dc.UserOrganizations
					 .Join(dc.Profiles,
						   uo => uo.UserId,
						   p => p.UserId,
						   (uo, p) => new { uo, p })
					 .Join(dc.aspnet_Memberships,
						   joined => joined.uo.UserId,
						   m => m.UserId,
						   (joined, m) => new { joined.uo, joined.p, m })
					 .Where(joined => joined.uo.OrganizationId == new Guid(organizationId) &&
									  (joined.p.Firstname.Contains(searchTerm) || joined.p.Lastname.Contains(searchTerm)) &&
									  joined.m.IsLockedOut == false &&
									  joined.m.IsApproved == true)
					 .Select(joined => new { FullName = joined.p.Firstname + " " + joined.p.Lastname, UserId = joined.uo.UserId })
					 .ToList<object>();
		}
	}


	[WebMethod]
	public static List<object> GetPositions(string organizationId)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			return dc.Positions
					 .Where(p => p.OrganizationId == new Guid(organizationId))
					 .OrderBy(o => o.Name)
					 .Select(p => new { p.Name, p.PositionId })
					 .ToList<object>();
		}
	}

	[WebMethod]
	public static object AddTimesheet(string organizationEventId, string organizationId, string userId, string positionId, string description, string deploymentDate, string arrivalTime, string departureTime)
	{
		try
		{
			using (var dc = new CrowdReliefDBDataContext())
			{
				Guid userOrganizationEventId = Guid.NewGuid();
				UserOrganizationEvent userOrganizationEvent = new UserOrganizationEvent();
				userOrganizationEvent.UserOrganizationEventId = userOrganizationEventId;
				userOrganizationEvent.UserId = new Guid(userId);
				userOrganizationEvent.OrganizationEventId = new Guid(organizationEventId);
				userOrganizationEvent.CreatedOn = DateTime.Now;
				dc.UserOrganizationEvents.InsertOnSubmit(userOrganizationEvent);
				dc.SubmitChanges();

				// Insert into Timesheet
				var timesheet = new Timesheet
				{
					TimesheetId = Guid.NewGuid(),
					UserId = new Guid(userId),
					OrganizationId = new Guid(organizationId),
					UserOrganizationEventId = userOrganizationEventId,
					Description = description,
					TimeIn = DateTime.Parse(deploymentDate + " " + arrivalTime),
					TimeOut = DateTime.Parse(deploymentDate + " " + departureTime),
					CreatedOn = DateTime.Now
				};
				dc.Timesheets.InsertOnSubmit(timesheet);
				dc.SubmitChanges();

				// Return success
				return new
				{
					success = true,
					newRecordHtml = "<div class='user-detail'><strong>" + timesheet.Description + "</strong></div>"
				};
			}
		}
		catch (Exception ex)
		{
			return new { success = false, message = ex.Message };
		}
	}


	private void BindDeployments()
	{
		using (var dc = new CrowdReliefDBDataContext())
		{

			var deployments = from oe in dc.OrganizationEvents
							  join ev in dc.Events on oe.EventId equals ev.EventId
							  where oe.OrganizationId == new Guid(organizationId)
							  group new
							  {
								  DeploymentName = oe.CampaignName,
								  DisasterName = ev.Name,
								  OrganizationEventId = oe.OrganizationEventId,
								  BeginDate = oe.BeginDate // Include BeginDate for sorting
							  } by new
							  {
								  oe.CampaignName,
								  ev.Name,
								  oe.OrganizationEventId,
								  oe.BeginDate // Group by BeginDate to ensure distinct results
							  } into grouped
							  orderby grouped.Key.BeginDate descending // Sort by BeginDate
							  select new
							  {
								  DeploymentName = grouped.Key.CampaignName,
								  DisasterName = grouped.Key.Name,
								  OrganizationEventId = grouped.Key.OrganizationEventId,
								  BeginDate = grouped.Key.BeginDate // Include BeginDate in the result if needed
							  };

			rptDeployments.DataSource = deployments.ToList();
			rptDeployments.DataBind();
		}
	}

	[WebMethod]
	public static object UpdateTimesheet(string userId, string timeIn, string timeOut)
	{
		try
		{
			using (var dc = new CrowdReliefDBDataContext())
			{
				var timesheet = dc.Timesheets.SingleOrDefault(ts => ts.UserId == new Guid(userId));
				if (timesheet != null)
				{
					timesheet.TimeIn = DateTime.Parse(timeIn);
					timesheet.TimeOut = DateTime.Parse(timeOut);
					dc.SubmitChanges();
				}
			}

			return new { success = true };
		}
		catch (Exception ex)
		{
			// Log the exception as needed
			return new { success = false, message = ex.Message };
		}
	}
	protected void rptTeamMembers_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			// The repeater is now bound to TimesheetHelper.TeamMemberDto objects
			var member = (TimesheetHelper.TeamMemberDto)e.Item.DataItem;
			var rptTimePeriods = (Repeater)e.Item.FindControl("rptTimePeriods");

			if (rptTimePeriods != null)
			{
				rptTimePeriods.DataSource = member.TimePeriods;
				rptTimePeriods.DataBind();
			}
		}
	}

	protected void rptDeployments_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			dynamic deployment = e.Item.DataItem;
			Guid organizationEventId = (Guid)DataBinder.Eval(e.Item.DataItem, "OrganizationEventId");
			Repeater rptTeamMembers = (Repeater)e.Item.FindControl("rptTeamMembers");

			// Use the DTO that matches the repeater columns (uses TimePunch pairing internally)
			var teamMembers = TimesheetHelper.GetEventTeamMembers(organizationEventId);

			if (teamMembers != null && rptTeamMembers != null)
			{
				rptTeamMembers.DataSource = teamMembers;
				rptTeamMembers.DataBind();
			}
		}
	}

	//protected void rptDeployments_ItemDataBound(object sender, RepeaterItemEventArgs e)
	//{
	//	if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
	//	{
	//		Guid OrganizationEventId = (Guid)DataBinder.Eval(e.Item.DataItem, "OrganizationEventId");
	//		var rptUsers = (Repeater)e.Item.FindControl("rptUsers");

	//		using (var dc = new CrowdReliefDBDataContext())
	//		{
	//			var users = (from ts in dc.Timesheets
	//						 join p in dc.Profiles on ts.UserId equals p.UserId
	//						 join net in dc.aspnet_Memberships on p.UserId equals net.UserId
	//						 join uoe in dc.UserOrganizationEvents on p.UserId equals uoe.UserId
	//						 join oe in dc.OrganizationEvents on uoe.OrganizationEventId equals oe.OrganizationEventId
	//						 where oe.OrganizationEventId == OrganizationEventId
	//						 && ts.UserOrganizationEventId == uoe.UserOrganizationEventId
	//						 && uoe.OrganizationEventId == oe.OrganizationEventId // Ensure the UserOrganizationEventId matches
	//						 && ts.IsDeleted == false
	//						 group new
	//						 {
	//							 TimesheetId = ts.TimesheetId,
	//							 Description = ts.Description,
	//							 FullName = p.Firstname + " " + p.Lastname,
	//							 Email = net.Email,
	//							 PhoneNumber = p.PhoneNumber,
	//							 TimeIn = ts.TimeIn,
	//							 TimeOut = ts.TimeOut,
	//							 TotalTime = ts.TimeOut.HasValue ? ts.TimeOut.Value - ts.TimeIn : (TimeSpan?)null,
	//							 UserId = ts.UserId,
	//							 IsApproved = ts.IsApproved
	//						 } by new
	//						 {
	//							 ts.TimesheetId,
	//							 ts.Description,
	//							 p.Firstname,
	//							 p.Lastname,
	//							 net.Email,
	//							 p.PhoneNumber,
	//							 ts.TimeIn,
	//							 ts.TimeOut,
	//							 ts.UserId,
	//							 ts.IsApproved
	//						 } into grouped
	//						 orderby grouped.Key.TimeIn descending // Apply sorting here
	//						 select new
	//						 {
	//							 TimesheetId = grouped.Key.TimesheetId,
	//							 Description = grouped.Key.Description,
	//							 FullName = grouped.Key.Firstname + " " + grouped.Key.Lastname,
	//							 Email = grouped.Key.Email,
	//							 PhoneNumber = grouped.Key.PhoneNumber,
	//							 TimeIn = grouped.Key.TimeIn,
	//							 TimeOut = grouped.Key.TimeOut,
	//							 TotalTime = grouped.Key.TimeOut.HasValue
	//								 ? grouped.Key.TimeOut.Value - grouped.Key.TimeIn
	//								 : (TimeSpan?)null,
	//							 UserId = grouped.Key.UserId,
	//							 IsApproved = grouped.Key.IsApproved
	//						 }).ToList() // Execute the query and bring the data into memory
	//						 .Select(user => new
	//						 {
	//							 user.TimesheetId,
	//							 user.Description,
	//							 user.FullName,
	//							 user.Email,
	//							 user.PhoneNumber,
	//							 TimeIn = user.TimeIn,
	//							 TimeOut = user.TimeOut,
	//							 TimeOutDisplay = user.TimeOut.HasValue ? user.TimeOut.Value.ToString("M/d/yyyy h:mm tt") : "NA",
	//							 TotalTime = user.TotalTime.HasValue
	//								 ? FormatTimeSpan(user.TotalTime.Value)
	//								 : "0:00",
	//							 IsTotalTimeRed = user.TotalTime.HasValue &&
	//									 (user.TotalTime.Value.TotalHours > 8 ||
	//									  (user.TotalTime.Value.TotalHours >= -0.0001 && user.TotalTime.Value.TotalHours <= 0.0001)), // Check if TotalTime is effectively zero, // Add this property
	//							 user.UserId,
	//							 user.IsApproved
	//						 }).ToList();

	//			rptUsers.DataSource = users;
	//			rptUsers.DataBind();
	//		}
	//	}
	//}

	[WebMethod]
	public static object UpdateTimeOut(string timesheetId, string timeIn, int hours)
	{
		try
		{
			using (var dc = new CrowdReliefDBDataContext())
			{
				// Find the timesheet by TimesheetId
				var timesheet = dc.Timesheets.SingleOrDefault(ts => ts.TimesheetId == new Guid(timesheetId));
				if (timesheet != null)
				{
					DateTime timeInDate = DateTime.Parse(timeIn);
					DateTime timeOut = timeInDate.AddHours(hours);

					// Ensure TimeOut does not exceed midnight
					if (timeOut.Date > timeInDate.Date)
					{
						timeOut = timeInDate.Date.AddDays(1).AddTicks(-1); // Set to 11:59:59 PM
					}

					timesheet.TimeOut = timeOut;
					dc.SubmitChanges();

					// Calculate TotalTime
					var totalTime = timesheet.TimeOut.HasValue
						? (timesheet.TimeOut.Value - timesheet.TimeIn).TotalHours.ToString("0.00")
						: "0";

					// Return updated values
					return new
					{
						success = true,
						timeOutDisplay = timesheet.TimeOut.HasValue
							? timesheet.TimeOut.Value.ToString("M/d/yyyy h:mm tt")
							: "NA",
						totalTime = totalTime
					};
				}
				else
				{
					return new { success = false, message = "Timesheet not found." };
				}
			}
		}
		catch (Exception ex)
		{
			// Log the exception as needed
			return new { success = false, message = ex.Message };
		}
	}


	// Helper method to format TimeSpan as hours:minutes
	private string FormatTimeSpan(TimeSpan timeSpan)
	{
		int hours = (int)timeSpan.TotalHours;
		int minutes = timeSpan.Minutes;
		return string.Format("{0}:{1:D2}", hours, minutes); // Ensures two-digit minutes
	}
}

// Supporting models (compatible with C#5)
public class Deployment
{
    public string DeploymentName { get; set; }
    public string DisasterName { get; set; }
    public List<TeamMember> TeamMembers { get; set; }
}

public class TeamMember
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Description { get; set; }
    public bool IsTotalTimeRed { get; set; }
    public double TotalTime { get; set; }
    public int UserId { get; set; }
    public List<TimePeriod> TimePeriods { get; set; }
}

public class TimePeriod
{
    public int TimesheetId { get; set; }
    public DateTime TimeIn { get; set; }
    public DateTime? TimeOut { get; set; }

    public string TimeOutDisplay
    {
        get { return TimeOut != null ? TimeOut.Value.ToString("M/d/yyyy h:mm tt") : "Pending"; }
    }

    public string TimeInFormatted
    {
        get { return TimeIn.ToString("M/d/yyyy h:mm tt"); }
    }

    public DateTime Start
    {
        get { return TimeIn; }
    }
}

// Placeholder repository (mock)
public static class Repository
{
    public static List<Deployment> GetDeployments()
    {
        return new List<Deployment>
        {
            new Deployment
            {
                DeploymentName = "Shelter Ops",
                DisasterName = "Flood 2023",
                TeamMembers = new List<TeamMember>
                {
                    new TeamMember
                    {
                        FullName = "Jane Doe",
                        Email = "jane@example.com",
                        PhoneNumber = "123-456-7890",
                        Description = "Shelter logistics",
                        IsTotalTimeRed = false,
                        TotalTime = 16,
                        UserId = 1,
                        TimePeriods = new List<TimePeriod>
                        {
                            new TimePeriod { TimesheetId = 101, TimeIn = DateTime.Now.AddHours(-8), TimeOut = DateTime.Now },
                            new TimePeriod { TimesheetId = 102, TimeIn = DateTime.Now.AddDays(-1).AddHours(-6), TimeOut = DateTime.Now.AddDays(-1) }
                        }
                    }
                }
            }
        };
    }
}