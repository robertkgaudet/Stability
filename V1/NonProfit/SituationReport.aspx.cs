using CrowdRelief;
using Microsoft.IdentityModel.Tokens;
using Stability;
using System;
using System.Activities.Tracking;
using System.Collections.Generic;
using System.Data.Linq.SqlClient;
using System.Diagnostics.Contracts;
using System.EnterpriseServices.CompensatingResourceManager;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_NonProfit_SituationReport : BaseWebForm
{
	public string _logo;
	public string _teamName;
	public string _teamSquareLogo;
	public string _teamDescription;
	public string _pageName;
	public string _organizationId;
	public string _nonProfitDropDown;
	public string _coverImage;
	public DateTime _deploymentDate = DateTime.Now;

	public string _disasterName;
	public string _deploymentStatus;
	public string _deploymentName;
	public string _deploymentAddress;
	public string _deploymentBeginDate;
	public string _deploymentEndDate;
	public string _elderlyPopulation;
	public string _disasterType;
	public string _deploymentCounty;
	public string _totalDaysDeployed;
	public string _currentDaysDeployed;
	public string _totalVolunteersToday;
	public string _totalVolunteersDeployed;
	public string _totalHoursToday;
	public string _totalFinancialImpactToday;

	public string organizationId = string.Empty;
	public string organizationEventId = string.Empty;
	public string availableDates = string.Empty;
	public string teamCounts = string.Empty;
	public string urlFriendlyName = string.Empty;
	public string hasTimeSheetRowColor = string.Empty;
	public string profilePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["profilePhotoFolder"].ToString();
	TeamRoles teamRoles;

	protected void Page_Load(object sender, EventArgs e)
	{
		#region HEADER PROPERTIES
		////////////////////////
		//BEGIN HEADER PROPERTIES
		////////////////////////

		//ucTeamFooter.PageName = "impactBrief";
		//ucTeamHeader.PageName = "Impact Brief";

		urlFriendlyName		= Request.QueryString["urlFriendlyName"];
		organizationId		= Request.QueryString["organizationId"];
		organizationEventId = Request.QueryString["organizationEventId"];

		string causePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["causePhotoFolder"].ToString();
		_coverImage = causePhotoFolder + "businesscoverimage.png";

		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		if (!String.IsNullOrEmpty(urlFriendlyName))
		{
			//Get and set the org id.
			var organizationIdCheck = (from o in dc.Organizations
									   where o.URLFriendlyName == urlFriendlyName
									   select new { o.OrganizationId }).SingleOrDefault();

			if (organizationIdCheck.OrganizationId != Guid.Empty)
			{
				organizationId = organizationIdCheck.OrganizationId.ToString();
				// You can now use organizationId safely
			}
		}
		ucActivityDashboard.OrganizationId = organizationId;
		var organization = (from o in dc.Organizations
							where o.OrganizationId == new Guid(organizationId)
							select new { o.Name, o.LogoSquare, o.Description, o.Logo, o.CoverImage, o.URLFriendlyName }).SingleOrDefault();

		string squareLogo = "/V1/Images/Logo-Placeholder.png";
		if (organization != null)
		{
			if (organization.CoverImage != null)
			{
				_coverImage = causePhotoFolder + organization.CoverImage;
			}

			//ucTeamHeader.CoverImage = _coverImage;
			//ucTeamHeader.TeamDescription = organization.Description;
			//ucTeamHeader._teamTitle = organization.Name;
			//ucTeamHeader.URLFriendlyPageName = organization.URLFriendlyName;

			if (!string.IsNullOrEmpty(organization.LogoSquare))
			{
				string virtualPath_square = "/site/Images/Logos/" + organization.LogoSquare;
				string physicalPath_square = Server.MapPath(virtualPath_square);

				if (System.IO.File.Exists(physicalPath_square))
				{
					squareLogo = virtualPath_square;
				}
			}

			//Master.PageTitle = organization.Name + " Programs on Stability";
			//Master.PageDescription = organization.Description;
			//Master.FbDescription = organization.Description;
			//Master.FbImage = _coverImage;
			//Master.FbSite_name = organization.Name + " Programs on Stability";

			_teamName = organization.Name;
			//ucTeamFooter.TeamName = organization.Name;
			//ucTeamFooter.OrganizationId = organizationId;
			//ucTeamHeader.OrganizationId = organizationId;
			//ucTeamHeader.TeamLogo = squareLogo;
			imgTeamLogo.ImageUrl = squareLogo;
			//Master.FbImageType = "image/jpg";
			//Master.FbURL = Request.Url.AbsoluteUri;

			//ucTeamHeader.Logo = logo;
			//ucTeamHeader.OrganizationId = organizationId;
			//ucTeamHeader.PageName = "Programs";
			//ucTeamHeader.TeamDescription = organization.Description;
			//ucTeamHeader.TeamName = organization.Name;
			//ucTeamHeader.TeamSquareLogo = squareLogo;
		}

		bool isOwner = false;
		if (User.Identity.IsAuthenticated == true)
		{
			var userOrganizationOwner = (from uo in dc.UserOrganizations
										 join o in dc.Organizations on uo.OrganizationId equals o.OrganizationId
										 where o.OwnerId == new Guid(Membership.GetUser().ProviderUserKey.ToString()) && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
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

		if (!IsPostBack)
		{
			teamRoles = TeamRoleService.GetTeamRoles(userId, new Guid(organizationId), User.IsInRole("Administrator"));
			// Get query string values
			_deploymentDate = DateTime.Parse(Request.QueryString["date"]);
			organizationEventId = BindOrganizationEvents(organizationId, _deploymentDate, organizationEventId);

			hypDeploymentBoard.NavigateUrl = "/DeploymentBoard/" + urlFriendlyName + "/" + _deploymentDate.ToString("yyyy-MM-dd");
			if (!String.IsNullOrEmpty(organizationEventId))
			{
				//BindUserTime(new Guid(organizationId), _deploymentDate);
				BindDeployments(new Guid(organizationId), _deploymentDate);
				LoadTeamCountGraph(organizationId, _deploymentDate);
				LoadReportData(organizationId, organizationEventId, _deploymentDate);
				BindParticipants(organizationEventId, _deploymentDate);
				// Fetch OrganizationEvents and bind to the dropdown
			}
		}


		
		//Get the AVAILABLE POSITIONS
		// Fetch the positions
		// Get the AVAILABLE POSITIONS (safe: only run when we have a valid organizationEventId)
		Guid parsedOrgEventId;
		if (Guid.TryParse(organizationEventId, out parsedOrgEventId))
		{
			var positions = from po in dc.Positions
							join oep in dc.OpenPositions on po.PositionId equals oep.PositionId
							join oe in dc.OrganizationEvents on oep.OrganizationEventId equals oe.OrganizationEventId
							where oe.OrganizationEventId == parsedOrgEventId
								  && oep.IsDeleted == false
							select new
							{
								po.Description,
								po.PositionId,
								po.IsRemote,
								po.Name,
								po.RequiresCertification,
								po.RequiresDeployment,
								po.RequiresTraining,
								oep.ArrivalTime,
								oep.DepartureTime,
								oep.HasDate,
								oep.NumberNeeded,
								oe.OrganizationEventId,
								oep.OrganizationEventPositionId,
								oep.DeploymentDate,
								oep.VolunteerHourlyRate
							};

			// Filter by the page deployment date (oep.DeploymentDate is nullable in DB)
			positions = positions.Where(x => x.DeploymentDate == _deploymentDate);

			var positionsList = positions.ToList();
			if (positionsList.Any())
			{
				rptPositions.DataSource = positionsList;
				rptPositions.DataBind();
			}
			else
			{
				rptPositions.DataSource = null;
				rptPositions.DataBind();
			}
		}
		else
		{
			// no valid organization event id -> clear repeater safely
			rptPositions.DataSource = null;
			rptPositions.DataBind();
		}
	}

	protected void rptPositions_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		//Get the positions for each date.
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{

			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
			RepeaterItem dataItem = (RepeaterItem)e.Item;
			Guid organizationEventId = (Guid)DataBinder.Eval(dataItem.DataItem, "OrganizationEventId");
			Guid positionId = (Guid)DataBinder.Eval(dataItem.DataItem, "PositionId");
			Guid organizationEventPositionId = (Guid)DataBinder.Eval(dataItem.DataItem, "OrganizationEventPositionId");
			String position = (string)DataBinder.Eval(dataItem.DataItem, "Name");
			String description = (string)DataBinder.Eval(dataItem.DataItem, "Description");
			bool isRemote = (bool)DataBinder.Eval(dataItem.DataItem, "IsRemote");
			int numberNeeded = (int)DataBinder.Eval(dataItem.DataItem, "NumberNeeded");
			decimal? volunteerHourlyRate = DataBinder.Eval(dataItem.DataItem, "VolunteerHourlyRate") as decimal?;

			bool alreadyInPosition = false;

			bool isUserIdOwner = IsUserIdOwner(organizationId, userId.ToString());
			bool isUserTeamAdministrator = IsUserTeamAdministrator(organizationId, userId.ToString());

			//DateTime deploymentDate = DateTime.MinValue;
			//if (DataBinder.Eval(dataItem.DataItem, "DeploymentDate") != null)
			//{
			//	deploymentDate = (DateTime)DataBinder.Eval(dataItem.DataItem, "DeploymentDate");
			//}

			TimeSpan arrivalTime = TimeSpan.Zero;
			if (DataBinder.Eval(dataItem.DataItem, "ArrivalTime") != null)
			{
				arrivalTime = (TimeSpan)DataBinder.Eval(dataItem.DataItem, "ArrivalTime");
			}

			TimeSpan departureTime = TimeSpan.Zero;
			if (DataBinder.Eval(dataItem.DataItem, "DepartureTime") != null)
			{
				departureTime = (TimeSpan)DataBinder.Eval(dataItem.DataItem, "DepartureTime");
			}

			bool hasDate = (bool)DataBinder.Eval(dataItem.DataItem, "HasDate");

			Label lblPosition = (Label)e.Item.FindControl("lblPosition");
			Label lblTime = (Label)e.Item.FindControl("lblTime");
			Literal litRemainingPositions = (Literal)e.Item.FindControl("litRemainingPositions");
			//Literal litPostionDetails = (Literal)e.Item.FindControl("litPostionDetails");
			Literal litParticipants = (Literal)e.Item.FindControl("litParticipants");
			HyperLink hypGetTrained = (HyperLink)e.Item.FindControl("hypGetTrained");

			hypGetTrained.NavigateUrl = "/V1/NonProfit/TeamRole.aspx?organizationId=" + organizationId +"&positionId=" + positionId;
			//hypGetTrained.Text = "Position Description and Training";

			//Check for signups and count.
			var ClaimedPositions = (from uoep in dc.ClaimedPositions
												  join p in dc.Profiles on uoep.UserId equals p.UserId
													join u in dc.aspnet_Memberships on p.UserId equals u.UserId
													where uoep.OrganizationEventPositionId == organizationEventPositionId
													select new { uoep, p, u.Email }).Distinct().OrderBy(o => o.uoep.CreatedOn).ToList();

			int userSelectedPositionCount = numberNeeded - ClaimedPositions.Count();
			

			litRemainingPositions.Text = userSelectedPositionCount + "/" + numberNeeded.ToString() + " remaining";





			//--------- BEGIN GET THE TIME INFO --------------
			DateTime arrivalDateTime = DateTime.MinValue;
			DateTime dpeartDateTime = DateTime.MinValue;
			if (arrivalTime != TimeSpan.Zero)
			{ 
				arrivalDateTime = DateTime.Today.Add(arrivalTime);
			}
			if (arrivalTime != TimeSpan.Zero)
			{
				dpeartDateTime = DateTime.Today.Add(departureTime);
			}

			// Format to 12-hour clock with AM/PM
			string formattedArrivalTime = arrivalDateTime != DateTime.MinValue ? arrivalDateTime.ToString("h:mmtt") : string.Empty;
			string formattedDepartureTime = dpeartDateTime != DateTime.MinValue ? dpeartDateTime.ToString("h:mmtt") : string.Empty;
			string time = string.Empty;
			if(formattedArrivalTime != string.Empty && formattedDepartureTime != string.Empty)
			{
				time = formattedArrivalTime + " to " + formattedDepartureTime;
			}
			else if
			(!String.IsNullOrEmpty(formattedArrivalTime))
			{ 
				time = "Arrive at " + formattedArrivalTime;
			}
			else
			{
				time = "Arrive anytime";
			}

			lblTime.Text = time;
			//--------- END GET THE TIME INFO --------------

			string details = description;
			//litPostionDetails.Text = (isRemote ? "Remote: YES - This can be a remote position." : "Remote: NO - Requires on site work.") + "<Br>Description: " + details;
			if (User.IsInRole("administrator") || isUserIdOwner || isUserTeamAdministrator)
			{
				// Format the rate if it has a value, otherwise use "N/A"
				string rateText = volunteerHourlyRate.HasValue
				? string.Format(" (${0:0.00}) <span class='small'>*rate visible to admins only</span>", volunteerHourlyRate.Value)
				: " (Rate N/A) <span class='small'>*rate visible to admins only</span>";

				// Append the rate text to the position name
				position += rateText;
			}
			lblPosition.Text = position;
		}
	}

	private string BindOrganizationEvents(string organizationId, DateTime deploymentDate, string organizationEventId)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			// Parse the date from the query string
			// Filter OrganizationEvents based on the deploymentDate
			var organizationEvents = (from oe in dc.OrganizationEvents
									  where oe.OrganizationId == new Guid(organizationId)
											&& oe.BeginDate <= deploymentDate // On or after the BeginDate
											&& oe.EndDate >= deploymentDate   // On or before the EndDate
									  orderby oe.BeginDate descending
									  select new
									  {
										  oe.OrganizationEventId,
										  oe.CampaignName // Use CampaignName for the label
									  }).ToList();

			lblDeploymentCount.Text = "No deployments/events found for " + deploymentDate.ToShortDateString() + ".";
			if (organizationEvents.Count > 0)
			{
				var topRecord = organizationEvents.First();
				lblDeploymentCount.Text = organizationEvents.Count + " deployments/events found for " + deploymentDate.ToShortDateString() + ".";
				if(organizationEvents.Count == 1 || String.IsNullOrEmpty(organizationEventId))
				{
					organizationEventId = topRecord.OrganizationEventId.ToString();
				}

				if(organizationEvents.Count > 1)
				{
					// Serialize the data to JSON for use in JavaScript
					var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
					string organizationEventsJson = serializer.Serialize(organizationEvents);

					// Register the JSON data as a JavaScript variable
					ClientScript.RegisterStartupScript(this.GetType(), "OrganizationEventsData",
						string.Format("var organizationEvents = {0};", organizationEventsJson), true);

					divHideDeploymentSelect.Visible = true;
				}
			}

			return organizationEventId;
		}
	}







	[WebMethod]
	public static object GetUserEventPositions(string userId, string organizationEventId)
	{
		using (var dc = new CrowdReliefDBDataContext()) // Replace with your actual DataContext
		{
			var results = (from ep in dc.ClaimedPositions
						   join op in dc.OpenPositions on ep.OrganizationEventPositionId equals op.OrganizationEventPositionId
						   join pr in dc.Profiles on ep.UserId equals pr.UserId
						   join am in dc.aspnet_Memberships on pr.UserId equals am.UserId
						   where op.OrganizationEventId == new Guid(organizationEventId)
						   && ep.UserId == new Guid(userId)
						   select new
						   {
							   Fullname = pr.Firstname + " " + pr.Lastname,
							   op.ArrivalTime,
							   op.DepartureTime,
							   op.IsRemote,
							   PositionName = op.Position.Name,
							   op.DeploymentDate,
							   am.LastLoginDate,
							   pr.PhoneNumber,
							   am.Email,
							   ep.UserId
						   }).Distinct().OrderBy(o => o.DeploymentDate).ToList();

			// Handle formatting and null values after retrieval
			var formattedResults = results.Select(r => new
			{
				r.Fullname,
				r.ArrivalTime,
				r.DepartureTime,
				r.IsRemote,
				r.PositionName,
				DeploymentDate = r.DeploymentDate.HasValue
					? r.DeploymentDate.Value.ToString("ddd, MMM dd, yyyy")
					: "TBD", // Format the date and handle nulls
				r.LastLoginDate,
				r.PhoneNumber,
				r.Email,
				r.UserId
			}).ToList();

			return formattedResults.ToList();
		}
	}

	public void LoadReportData(string organizationId, string organizationEventId, DateTime deploymentDate)
	{
		if (deploymentDate != null)
		{
			// Fetch deployment details
			var service = new DeploymentDetailsService();
			var deploymentDetails = service.GetDeploymentDetails(
				organizationEventId: new Guid(organizationEventId),
				organizationId: new Guid(organizationId), // Replace with actual OrganizationId
				todaysDate: deploymentDate
			);

			if (deploymentDetails != null)
			{
				_disasterName = deploymentDetails.DisasterName;
				_deploymentStatus = deploymentDetails.DeploymentStatus;
				_deploymentName = deploymentDetails.DeploymentName;
				if(deploymentDetails.Location != null)
				{ 
					_deploymentAddress = deploymentDetails.Location.StreetAddress
						+ "<br>" + deploymentDetails.Location.City
						+ ", " + deploymentDetails.Location.State
						+ " " + deploymentDetails.Location.Zip;
				}
				_deploymentBeginDate = deploymentDetails.DeploymentBeginDate != null ? Convert.ToDateTime(deploymentDetails.DeploymentBeginDate).ToShortDateString() : "N/A";
				_deploymentEndDate = deploymentDetails.DeploymentEndDate != null ? Convert.ToDateTime(deploymentDetails.DeploymentEndDate).ToShortDateString() : "N/A";
				//_elderlyPopulation = deploymentDetails
				_disasterType = deploymentDetails.DisasterType;
				if (deploymentDetails.Location != null)
				{
					_deploymentCounty = deploymentDetails.Location.County;
				}
				_totalDaysDeployed = deploymentDetails.TotalDaysDeployed.ToString("N0");
				_currentDaysDeployed = deploymentDetails.CurrentDaysDeployed.ToString("N0");
				_totalVolunteersToday = deploymentDetails.Volunteers.TotalVolunteersToday.ToString("N0");
				_totalVolunteersDeployed = deploymentDetails.Volunteers.TotalDeployedVolunteers.ToString("N0");
				_totalHoursToday = deploymentDetails.Volunteers.TotalHoursToday.ToString("NO");
				_totalFinancialImpactToday = deploymentDetails.Volunteers.TotalImpactOfDeployment.ToString("C");
			}
		}
	}

	public void LoadTeamCountGraph(string organizationId, DateTime deploymentDate)
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		DateTime currentDate = deploymentDate;

		// Calculate the two-week range with today in the middle
		var startDate = currentDate.AddDays(-2); // 7 days before today
		var endDate = currentDate.AddDays(4);   // 7 days after today

		// Query to get user counts grouped by day
		//var query = from ur in dc.UserAvailableDates
		//			join uo in dc.UserOrganizations on ur.UserId equals uo.UserId
		//			where ur.DateAvailable.Date >= startDate.Date && ur.DateAvailable.Date <= endDate.Date
		//				  && uo.OrganizationId == new Guid(organizationId)
		//				  && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
		//			group ur by ur.DateAvailable.Date into g
		//			select new
		//			{
		//				Day = g.Key,
		//				UserCount = g.Select(ur => ur.UserId).Distinct().Count()
		//			};

		var query = from uoep in dc.ClaimedPositions
					join oep in dc.OpenPositions on uoep.OrganizationEventPositionId equals oep.OrganizationEventPositionId
					join oe in dc.OrganizationEvents on oep.OrganizationEventId equals oe.OrganizationEventId
					where oe.OrganizationId == new Guid(organizationId) // Filter by organizationId
						  && oep.DeploymentDate >= startDate.Date        // Filter by startDate
						  && oep.DeploymentDate <= endDate.Date          // Filter by endDate
					group uoep by oep.DeploymentDate into g              // Group by DeploymentDate
					select new
					{
						Day = g.Key,                         // Group key (DeploymentDate)
						UserCount = g.Count() // Count distinct UserId
					};

		var result = query.ToList();

		// Ensure all days in the range are represented
		List<string> days = new List<string>();
		List<int> userCounts = new List<int>();

		for (DateTime date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
		{
			days.Add(String.Format("\"{0}\"", date.ToString("M/dd"))); // Format day as "Month Day"
			var dayData = result.FirstOrDefault(r => r.Day == date);
			userCounts.Add(dayData != null ? dayData.UserCount : 0); // Add 0 if no data for the day
		}

		string daysString = String.Join(", ", days);
		string userCountsString = String.Join(", ", userCounts);

		availableDates = daysString;
		teamCounts = userCountsString;
	}

	private void BindDeployments(Guid organizationId, DateTime deploymentDate)
	{
		using (var db = new CrowdReliefDBDataContext())
		{
			var deployments = (from oe in db.OrganizationEvents
							   join e in db.Events on oe.EventId equals e.EventId
							   where oe.OrganizationId == organizationId 
									&& oe.IsActive == true
									 && deploymentDate >= oe.BeginDate // DeploymentDate is on or after BeginDate
									 && deploymentDate <= oe.EndDate   // DeploymentDate is on or before EndDate

							   orderby oe.BeginDate
							   select new
							   {
								   EventName = e.Name,
								   DeploymentName = oe.CampaignName // Assuming the Events table has a Location column
							   }).ToList();

			rptDeployments.DataSource = deployments;
			rptDeployments.DataBind();
		}
	}

	private TimeSpan? CalculateTotalTime(Guid userId, Guid organizationId, DateTime deploymentDate)
	{
		using (var db = new CrowdReliefDBDataContext())
		{
			var totalTime = (from ts in db.Timesheets
							 join uoep in db.UserOrganizationEvents on ts.UserOrganizationEventId equals uoep.UserOrganizationEventId
							 join oep in db.OpenPositions on uoep.OrganizationEventId equals oep.OrganizationEventId
							join oe in db.OrganizationEvents on oep.OrganizationEventId equals oe.OrganizationEventId
							 where ts.UserId == userId
								   && oe.OrganizationId == organizationId
								   && oep.DeploymentDate == deploymentDate
								   && ts.IsDeleted == false
							 select ts.TimeOut.HasValue
								 ? ts.TimeOut.Value - ts.TimeIn
								 : (TimeSpan?)null)
							 .ToList() // Bring data into memory
							 .Where(t => t.HasValue) // Filter out null values
							 .Aggregate((TimeSpan?)TimeSpan.Zero, (sum, next) => sum + next); // Sum up the total time

			return totalTime;
		}
	}
	private string FormatTotalTime(TimeSpan? totalTime)
	{
		if (!totalTime.HasValue)
		{
			return "0:00"; // Default value if totalTime is null
		}

		// Round the total time to the nearest minute
		TimeSpan roundedTime = TimeSpan.FromMinutes(Math.Round(totalTime.Value.TotalMinutes));

		// Format the TimeSpan into a 12-hour time format (hh:mm)
		return string.Format("{0}:{1:D2}", (int)roundedTime.TotalHours, roundedTime.Minutes);
	}

	//private void BindParticipants(string organizationEventId, DateTime deploymentDate)
	//{
	//	using (var dc = new CrowdReliefDBDataContext())
	//	{
	//		Guid orgEventGuid = new Guid(organizationEventId);
	//		DateTime dayStart = deploymentDate.Date;
	//		DateTime dayEnd = dayStart.AddDays(1);

	//		// Claimed participants (grouped) — same shape we'll use for timesheet-only users
	//		var claimed = (from t0 in dc.OpenPositions
	//					   join t1 in dc.ClaimedPositions on t0.OrganizationEventPositionId equals t1.OrganizationEventPositionId
	//					   join t2 in dc.Profiles on t1.UserId equals t2.UserId
	//					   join t3 in dc.aspnet_Memberships on t2.UserId equals t3.UserId
	//					   join t4 in dc.Positions on t0.PositionId equals t4.PositionId
	//					   where t0.OrganizationEventId == orgEventGuid
	//							 && t0.DeploymentDate == deploymentDate
	//					   group t0 by new
	//					   {
	//						   t0.OrganizationEventId,
	//						   t0.ArrivalTime,
	//						   t0.DepartureTime,
	//						   t2.UserId,
	//						   t2.Firstname,
	//						   t2.Lastname,
	//						   t2.PhoneNumber,
	//						   t2.Address,
	//						   t2.City,
	//						   t2.State,
	//						   t2.Zip,
	//						   t2.ContactMethod,
	//						   t2.Title,
	//						   t2.Photo,
	//						   t2.VettingActive,
	//						   t3.Email,
	//						   t3.LastLoginDate,
	//						   PositionName = t4.Name
	//					   } into g
	//					   select new
	//					   {
	//						   g.Key.OrganizationEventId,
	//						   g.Key.ArrivalTime,
	//						   g.Key.DepartureTime,
	//						   g.Key.UserId,
	//						   g.Key.Firstname,
	//						   g.Key.Lastname,
	//						   PositionCount = g.Select(x => x.PositionId).Distinct().Count(),
	//						   g.Key.PhoneNumber,
	//						   g.Key.Address,
	//						   g.Key.City,
	//						   g.Key.State,
	//						   g.Key.Zip,
	//						   g.Key.ContactMethod,
	//						   g.Key.Title,
	//						   g.Key.Photo,
	//						   g.Key.VettingActive,
	//						   g.Key.Email,
	//						   g.Key.LastLoginDate,
	//						   g.Key.PositionName,
	//						   HasTimesheet = dc.Timesheets.Any(ts =>
	//							   ts.UserId == g.Key.UserId
	//							   && ts.OrganizationEventId == orgEventGuid
	//							   && ts.IsDeleted == false
	//							   && ts.TimePunch >= dayStart
	//							   && ts.TimePunch < dayEnd)
	//					   }).ToList(); // execute claimed

	//		// user ids that have timesheet rows for this event & date
	//		var timesheetUserIds = dc.Timesheets
	//								.Where(ts => ts.OrganizationEventId == orgEventGuid
	//										  && !ts.IsDeleted
	//										  && ts.TimePunch >= dayStart
	//										  && ts.TimePunch < dayEnd)
	//								.Select(ts => ts.UserId)
	//								.Distinct()
	//								.ToList();

	//		// claimed user ids
	//		var claimedUserIds = claimed.Select(c => c.UserId).Distinct().ToList();

	//		// timesheet-only user ids = in timesheets but not in claimed
	//		var timesheetOnlyIds = timesheetUserIds.Except(claimedUserIds).ToList();

	//		// build projection for timesheet-only users (same anonymous shape as claimed)
	//		var timesheetOnly = new List<dynamic>();
	//		if (timesheetOnlyIds.Any())
	//		{
	//			// fetch profile + membership data for those users
	//			timesheetOnly = (from p in dc.Profiles
	//							 join m in dc.aspnet_Memberships on p.UserId equals m.UserId
	//							 where timesheetOnlyIds.Contains(p.UserId)
	//							 select new
	//							 {
	//								 OrganizationEventId = orgEventGuid,
	//								 ArrivalTime = (TimeSpan?)null,
	//								 DepartureTime = (TimeSpan?)null,
	//								 UserId = p.UserId,
	//								 Firstname = p.Firstname,
	//								 Lastname = p.Lastname,
	//								 PositionCount = 0,
	//								 PhoneNumber = p.PhoneNumber,
	//								 Address = p.Address,
	//								 City = p.City,
	//								 State = p.State,
	//								 Zip = p.Zip,
	//								 ContactMethod = p.ContactMethod,
	//								 Title = p.Title,
	//								 Photo = p.Photo,
	//								 VettingActive = p.VettingActive,
	//								 Email = m.Email,
	//								 LastLoginDate = m.LastLoginDate,
	//								 PositionName = "(timesheet entry)",
	//								 HasTimesheet = true
	//							 }).ToList<dynamic>();
	//		}

	//		// combine claimed + timesheet-only into one list
	//		var combined = claimed.Cast<dynamic>().Concat(timesheetOnly).ToList();

	//		// final ordering: HasTimesheet first, then Lastname, then PositionName
	//		var ordered = combined
	//						.OrderByDescending(x => (bool)x.HasTimesheet)
	//						.ThenBy(x => (string)x.Lastname)
	//						.ThenBy(x => (string)x.PositionName)
	//						.ToList();

	//		rptParticipants.DataSource = ordered;
	//		rptParticipants.DataBind();
	//	}
	//}

private void BindParticipants(string organizationEventId, DateTime deploymentDate)
{
	using (var dc = new CrowdReliefDBDataContext())
	{
		Guid orgEventGuid = new Guid(organizationEventId);
		DateTime dayStart = deploymentDate.Date;
		DateTime dayEnd = dayStart.AddDays(1);

		// Claimed participants (grouped) with server-side TimesheetCount
		var claimed = (from t0 in dc.OpenPositions
					   join t1 in dc.ClaimedPositions on t0.OrganizationEventPositionId equals t1.OrganizationEventPositionId
					   join t2 in dc.Profiles on t1.UserId equals t2.UserId
					   join t3 in dc.aspnet_Memberships on t2.UserId equals t3.UserId
					   join t4 in dc.Positions on t0.PositionId equals t4.PositionId
					   where t0.OrganizationEventId == orgEventGuid
							 && t0.DeploymentDate == deploymentDate
					   group t0 by new
					   {
						   t0.OrganizationEventId,
						   t0.ArrivalTime,
						   t0.DepartureTime,
						   t2.UserId,
						   t2.Firstname,
						   t2.Lastname,
						   t2.PhoneNumber,
						   t2.Address,
						   t2.City,
						   t2.State,
						   t2.Zip,
						   t2.ContactMethod,
						   t2.Title,
						   t2.Photo,
						   t2.VettingActive,
						   t3.Email,
						   t3.LastLoginDate,
						   PositionName = t4.Name
					   } into g
					   select new
					   {
						   g.Key.OrganizationEventId,
						   g.Key.ArrivalTime,
						   g.Key.DepartureTime,
						   g.Key.UserId,
						   g.Key.Firstname,
						   g.Key.Lastname,
						   PositionCount = g.Select(x => x.PositionId).Distinct().Count(),
						   g.Key.PhoneNumber,
						   g.Key.Address,
						   g.Key.City,
						   g.Key.State,
						   g.Key.Zip,
						   g.Key.ContactMethod,
						   g.Key.Title,
						   g.Key.Photo,
						   g.Key.VettingActive,
						   g.Key.Email,
						   g.Key.LastLoginDate,
						   g.Key.PositionName,
						   // Server-side count of timesheets for this user/event/date
						   TimesheetCount = dc.Timesheets.Count(ts =>
							   ts.UserId == g.Key.UserId
							   && ts.OrganizationEventId == orgEventGuid
							   && ts.IsDeleted == false
							   && ts.TimePunch >= dayStart
							   && ts.TimePunch < dayEnd)
					   }).ToList(); // execute claimed

		// Map computed TimesheetCount to booleans
		var claimedWithFlags = claimed.Select(c => new
		{
			c.OrganizationEventId,
			c.ArrivalTime,
			c.DepartureTime,
			c.UserId,
			c.Firstname,
			c.Lastname,
			c.PositionCount,
			c.PhoneNumber,
			c.Address,
			c.City,
			c.State,
			c.Zip,
			c.ContactMethod,
			c.Title,
			c.Photo,
			c.VettingActive,
			c.Email,
			c.LastLoginDate,
			c.PositionName,
			HasTimesheet = c.TimesheetCount > 0,
			NeedsFix = (c.TimesheetCount % 2) == 1,
			TimesheetCount = c.TimesheetCount
		}).ToList<dynamic>();

		// user ids that have timesheet rows for this event & date
		var timesheetUserIds = dc.Timesheets
								.Where(ts => ts.OrganizationEventId == orgEventGuid
										  && !ts.IsDeleted
										  && ts.TimePunch >= dayStart
										  && ts.TimePunch < dayEnd)
								.Select(ts => ts.UserId)
								.Distinct()
								.ToList();

		// claimed user ids
		var claimedUserIds = claimedWithFlags.Select(c => (Guid)c.UserId).Distinct().ToList();

		// timesheet-only user ids = those in timesheets but not in claimed
		var timesheetOnlyIds = timesheetUserIds.Where(id => !claimedUserIds.Contains(id)).ToList();

		// build projection for timesheet-only users (same anonymous shape as claimed)
		var timesheetOnly = new List<dynamic>();
		if (timesheetOnlyIds.Any())
		{
			// fetch profile + membership data for those users and compute TimesheetCount server-side
			timesheetOnly = (from p in dc.Profiles
							 join m in dc.aspnet_Memberships on p.UserId equals m.UserId
							 where timesheetOnlyIds.Contains(p.UserId)
							 select new
							 {
								 OrganizationEventId = orgEventGuid,
								 ArrivalTime = (TimeSpan?)null,
								 DepartureTime = (TimeSpan?)null,
								 UserId = p.UserId,
								 Firstname = p.Firstname,
								 Lastname = p.Lastname,
								 PositionCount = 0,
								 PhoneNumber = p.PhoneNumber,
								 Address = p.Address,
								 City = p.City,
								 State = p.State,
								 Zip = p.Zip,
								 ContactMethod = p.ContactMethod,
								 Title = p.Title,
								 Photo = p.Photo,
								 VettingActive = p.VettingActive,
								 Email = m.Email,
								 LastLoginDate = m.LastLoginDate,
								 PositionName = "(timesheet entry)",
								 TimesheetCount = dc.Timesheets.Count(ts =>
									 ts.UserId == p.UserId
									 && ts.OrganizationEventId == orgEventGuid
									 && ts.IsDeleted == false
									 && ts.TimePunch >= dayStart
									 && ts.TimePunch < dayEnd)
							 }).ToList()
							 .Select(x => new
							 {
								 x.OrganizationEventId,
								 x.ArrivalTime,
								 x.DepartureTime,
								 x.UserId,
								 x.Firstname,
								 x.Lastname,
								 x.PositionCount,
								 x.PhoneNumber,
								 x.Address,
								 x.City,
								 x.State,
								 x.Zip,
								 x.ContactMethod,
								 x.Title,
								 x.Photo,
								 x.VettingActive,
								 x.Email,
								 x.LastLoginDate,
								 x.PositionName,
								 HasTimesheet = x.TimesheetCount > 0,
								 NeedsFix = (x.TimesheetCount % 2) == 1,
								 TimesheetCount = x.TimesheetCount
							 }).ToList<dynamic>();
		}

		// combine claimed + timesheet-only into one list
		var combined = claimedWithFlags.Cast<dynamic>().Concat(timesheetOnly).ToList();

		// final ordering: HasTimesheet first, then Lastname, then PositionName
		var ordered = combined
						.OrderByDescending(x => (bool)x.HasTimesheet)
						.ThenBy(x => (string)x.Lastname)
						.ThenBy(x => (string)x.PositionName)
						.ToList();

		rptParticipants.DataSource = ordered;
		rptParticipants.DataBind();
	}
}

protected void rptParticipants_ItemDataBound(object sender, RepeaterItemEventArgs e)
{
	if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
	{
		RepeaterItem dataItem = (RepeaterItem)e.Item;
		Literal litParticipantPhone = (Literal)e.Item.FindControl("litParticipantPhone");
		Literal litPositionName = (Literal)e.Item.FindControl("litPositionName");
		// Find the image control for the profile photo
		Image imgProfilePhoto = (Image)e.Item.FindControl("imgProfilePhoto");

		// Defensive reads from DataItem
		string phone = DataBinder.Eval(dataItem.DataItem, "PhoneNumber") as string ?? string.Empty;
		string positionName = DataBinder.Eval(dataItem.DataItem, "PositionName") as string ?? string.Empty;

		// Arrival/Departure may be null (timesheet-only rows). Read safely.
		object arrivalObj = DataBinder.Eval(dataItem.DataItem, "ArrivalTime");
		object departureObj = DataBinder.Eval(dataItem.DataItem, "DepartureTime");
		TimeSpan arrivalTime = arrivalObj != null ? (TimeSpan)arrivalObj : TimeSpan.Zero;
		TimeSpan departureTime = departureObj != null ? (TimeSpan)departureObj : TimeSpan.Zero;

		Guid userId = (Guid)DataBinder.Eval(dataItem.DataItem, "UserId");
		bool hasTimesheet = Convert.ToBoolean(DataBinder.Eval(dataItem.DataItem, "HasTimesheet"));
		bool needsFix = Convert.ToBoolean(DataBinder.Eval(dataItem.DataItem, "NeedsFix"));

		string userHasTimesheetEntry = string.Empty;
		if (hasTimesheet)
		{
			hasTimeSheetRowColor = "hasTimeSheetRowColor";
			// apply red color when NeedsFix is true
			string colorStyle = needsFix ? "color:#d9534f;" : "color:#008000;";
			string timeMessage = needsFix ? "Team Member Is Missing Time." : "Team Member Time Is Complete";
			userHasTimesheetEntry = "<i class=\"fa fa-clock-o pe-2x pull-left\" style=\"" + colorStyle + "\" data-toggle=\"tooltip\" data-placement=\"left\" title=\"" + timeMessage + "\"></i>";
		}

		// Use arrival/departure values safely; zero means "Arrive anytime"
		string arrivalFormatted = arrivalTime != TimeSpan.Zero ? DateTime.Today.Add(arrivalTime).ToString("h:mm tt") : string.Empty;
		string departureFormatted = departureTime != TimeSpan.Zero ? DateTime.Today.Add(departureTime).ToString("h:mm tt") : string.Empty;
		litPositionName.Text = userHasTimesheetEntry + " " + positionName + " <br>" +
			(!string.IsNullOrEmpty(arrivalFormatted) && !string.IsNullOrEmpty(departureFormatted)
				? arrivalFormatted + " - " + departureFormatted
				: (!string.IsNullOrEmpty(arrivalFormatted) ? "Arrive at " + arrivalFormatted : "Arrive anytime"));

		// Only show phone link to team roles
		if (teamRoles != null && (teamRoles.IsTeamAdministrator || teamRoles.IsTeamMember || teamRoles.IsTeamOwner))
		{
			litParticipantPhone.Text = BaseWebForm.FormatPhoneNumberAsLink(phone);
		}
		else
		{
			litParticipantPhone.Text = HttpUtility.HtmlEncode(phone);
		}

		var ucTeamLogo = (V1_UserControls_TeamLogo)e.Item.FindControl("ucTeamLogo");
		if (ucTeamLogo != null)
		{
			ucTeamLogo.UserId = userId;
			ucTeamLogo.LoadNameWithBadges();
		}

		// Fetch the most recent profile photo for the current user
		using (var db = new CrowdReliefDBDataContext())
		{
			var photo = (from pr in db.ProfilePhotos
						 join ph in db.Photos on pr.PhotoId equals ph.PhotoId
						 where pr.UserId == userId
						 orderby ph.CreatedOn descending
						 select ph.FilenameCropped).FirstOrDefault();

			// Set the profile photo or a default photo if none exists
			imgProfilePhoto.ImageUrl = !string.IsNullOrEmpty(photo)
				? profilePhotoFolder + photo
				: profilePhotoFolder + "profilepicture.png";
		}
	}
}


	// Add these methods inside the V1_NonProfit_SituationReport class

[WebMethod]
public static object SearchOrganizationMembers(string organizationId, string q)
{
    try
    {
        using (var dc = new CrowdReliefDBDataContext())
        {
            Guid orgGuid;
            if (!Guid.TryParse(organizationId, out orgGuid))
                return new object[0];

            var term = (q ?? "").Trim().ToLower();

            var results = (from uo in dc.UserOrganizations
                           join p in dc.Profiles on uo.UserId equals p.UserId
                           join m in dc.aspnet_Memberships on p.UserId equals m.UserId
                           where uo.OrganizationId == orgGuid
                                 && (string.IsNullOrEmpty(term)
                                     || p.Firstname.ToLower().Contains(term)
                                     || p.Lastname.ToLower().Contains(term)
                                     || (p.Firstname + " " + p.Lastname).ToLower().Contains(term))
                           orderby p.Firstname, p.Lastname
                           select new
                           {
                               UserId = p.UserId,
                               Fullname = p.Firstname + " " + p.Lastname,
                               Email = m.Email
                           }).Distinct().Take(25).ToList();

            return results;
        }
    }
    catch (Exception ex)
    {
        return new object[0];
    }
}

[WebMethod]
public static object GetOpenPositions(string organizationEventId, string deploymentDate)
{
    try
    {
        using (var dc = new CrowdReliefDBDataContext())
        {
            Guid oeId;
            if (!Guid.TryParse(organizationEventId, out oeId)) return new object[0];

            DateTime parsedDate;
            if (!DateTime.TryParse(deploymentDate, out parsedDate))
            {
                // if date missing/invalid, return empty to avoid unexpected results
                return new object[0];
            }
            DateTime targetDate = parsedDate.Date;

            // Fetch candidate rows (filter by event + deployment date + non-null position name)
            var candidates = (from op in dc.OpenPositions
                              join p in dc.Positions on op.PositionId equals p.PositionId
                              where op.OrganizationEventId == oeId
                                    && op.DeploymentDate == targetDate
                                    && p.Name != null
                                    && p.Name != "(Other)"    // exclude Other
                              select new
                              {
                                  op.OrganizationEventPositionId,
                                  PositionName = p.Name
                              }).ToList(); // materialize before grouping

            // Group by name to get distinct names only, choosing the first representative id
            var list = candidates
                        .GroupBy(x => x.PositionName)
                        .Select(g => new
                        {
                            OrganizationEventPositionId = g.First().OrganizationEventPositionId,
                            PositionName = g.Key
                        })
                        .OrderBy(x => x.PositionName)
                        .ToList();

            return list;
        }
    }
    catch (Exception)
    {
        return new object[0];
    }
}

[WebMethod]
public static object InsertClaimedPosition(string userId, string organizationEventPositionId, string organizationEventId, string organizationId, string deploymentDate)
{
    try
    {
        using (var dc = new CrowdReliefDBDataContext())
        {
            // Validate guids
            Guid userGuid, orgGuid, orgEventGuid;
            if (!Guid.TryParse(userId, out userGuid)) return new { success = false, message = "Invalid user id." };
            if (!Guid.TryParse(organizationId, out orgGuid)) return new { success = false, message = "Invalid organization id." };
            if (!Guid.TryParse(organizationEventId, out orgEventGuid)) return new { success = false, message = "Invalid organization event id." };

            Guid targetOpenPositionId = Guid.Empty;
			Guid.TryParse(organizationEventPositionId, out targetOpenPositionId);

            // Finally create ClaimedPosition record
            var cp = new ClaimedPosition
            {
				UserOrganizationEventPositionId = Guid.NewGuid(),
                OrganizationEventPositionId = targetOpenPositionId,
				OrganizationId = orgGuid,
				OrganizationEventId = orgEventGuid,
                UserId = userGuid,
                CreatedOn = DateTime.UtcNow,
            };

            dc.ClaimedPositions.InsertOnSubmit(cp);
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
	public static object GetUserEventTimesheets(string userId, string organizationEventId, string date)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			DateTime parsedDate;
			if (!DateTime.TryParse(date, out parsedDate))
			{
				parsedDate = DateTime.Today;
			}

			DateTime dayStart = parsedDate.Date;
			DateTime dayEnd = dayStart.AddDays(1);

				var rawRows = (from t in dc.Timesheets
			   where t.UserId == new Guid(userId)
				 && t.OrganizationEventId == new Guid(organizationEventId)
				 && t.TimePunch >= dayStart
				 && t.TimePunch < dayEnd
				 && t.IsDeleted == false
			   orderby t.TimePunch
			   select new
			   {
				   t.TimesheetId,
				   // single TimePunch is used now; make it nullable for consistent checks
				   TimePunch = t.TimePunch,
				   Description = t.Description,
				   TimeZone = t.TimeZone
			   }).ToList();

			// Get profile + email for header
				var profile = (from p in dc.Profiles
							   join m in dc.aspnet_Memberships on p.UserId equals m.UserId
							   where p.UserId == new Guid(userId)
							   select new
							   {
								   Fullname = p.Firstname + " " + p.Lastname,
								   PhoneNumber = p.PhoneNumber ?? string.Empty,
								   Email = m.Email ?? string.Empty
							   }).FirstOrDefault();

			// Compute total hours in memory
			// Compute total hours by pairing consecutive punches (1st with 2nd, 3rd with 4th, ...)
			TimeSpan total = TimeSpan.Zero;
			var orderedPunches = rawRows
				.Select(r => r.TimePunch)
				.Where(tp => tp.HasValue)
				.Select(tp => tp.Value)
				.OrderBy(tp => tp)
				.ToList();

			for (int i = 0; i + 1 < orderedPunches.Count; i += 2)
			{
				try
				{
					var diff = orderedPunches[i + 1] - orderedPunches[i];
					if (diff.TotalSeconds > 0) total += diff;
				}
				catch
				{
					// ignore invalid ranges
				}
			}
			

			int totalMinutes = (int)Math.Round(total.TotalMinutes);
			int hours = totalMinutes / 60;
			int minutes = totalMinutes % 60;
			string totalHoursString = string.Format("{0}h {1}m", hours, minutes);

			// Format items for the client
			var items = rawRows.Select(r => new
			{
				TimesheetId = r.TimesheetId,
				TimePunchIso = r.TimePunch.HasValue ? r.TimePunch.Value.ToString("yyyy-MM-ddTHH:mm") : string.Empty,
				TimePunchFormatted = r.TimePunch.HasValue ? r.TimePunch.Value.ToString("hh:mm tt") : string.Empty,
				Description = r.Description ?? string.Empty,
				TimeZone = r.TimeZone ?? string.Empty,
				// legacy fields kept as null (deprecated)
				TimeIn = (DateTime?)null,
				TimeOut = (DateTime?)null
			}).ToList();

			var result = new
			{
				Profile = profile ?? new { Fullname = string.Empty, PhoneNumber = string.Empty, Email = string.Empty },
				Items = items,
				TotalHours = totalHoursString,
				PunchCount = items.Count,
				NeedsFix = (items.Count % 2 == 1) // odd number of punches -> needs fix
			};

			return result;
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

	[WebMethod]
	public static object UpdateTimePunch(string timesheetId, string newTimeIso, string newDescription)
	{
		try
		{
			using (var dc = new CrowdReliefDBDataContext())
			{
				Guid id = new Guid(timesheetId);
				var ts = dc.Timesheets.FirstOrDefault(t => t.TimesheetId == id);
				if (ts == null) return new { success = false, message = "Timesheet not found." };

				DateTime parsed;
				if (DateTime.TryParse(newTimeIso, out parsed))
				{
					ts.TimePunch = parsed;
					// keep TimeIn/TimeOut unchanged if you prefer, or update one/both as desired:
					ts.TimeIn = parsed;
					ts.TimeOut = parsed;
				}

				ts.Description = newDescription;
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
	public static object InsertTimePunch(string description, string timePunchValue, string userTimeZone, string userLocalTimeValue, string timesheetUserId, string organizationId, string organizationEventId)
	{
		try
		{
			using (var dc = new CrowdReliefDBDataContext())
			{
				Guid userId = Guid.Empty;
				Guid orgId = Guid.Empty;
				Guid orgEventId = Guid.Empty;

				if (!Guid.TryParse(timesheetUserId, out userId))
					return new { success = false, message = "Invalid user id." };

				if (!Guid.TryParse(organizationId, out orgId))
					return new { success = false, message = "Invalid organization id." };

				if (!Guid.TryParse(organizationEventId, out orgEventId))
					return new { success = false, message = "Invalid organizationEvent id." };

				DateTime punchDateTime;
				if (!DateTime.TryParse(timePunchValue, out punchDateTime))
					punchDateTime = DateTime.Now;

				DateTime createdOn;
				if (!DateTime.TryParse(userLocalTimeValue, out createdOn))
					createdOn = DateTime.Now;

				var timesheet = new Timesheet
				{
					TimesheetId = Guid.NewGuid(),
					OrganizationId = orgId,
					OrganizationEventId = orgEventId,
					UserId = userId,
					TimePunch = punchDateTime,
					TimeIn = punchDateTime,
					TimeOut = punchDateTime,
					CreatedOn = createdOn,
					Description = description,
					TimeZone = userTimeZone,
					IsDeleted = false
				};

				dc.Timesheets.InsertOnSubmit(timesheet);
				dc.SubmitChanges();

				// Return the new id so the client can open/edit the new row immediately
				return new { success = true, timesheetId = timesheet.TimesheetId };
			}
		}
		catch (Exception ex)
		{
			// Consider server-side logging here instead of exposing message
			return new { success = false, message = ex.Message };
		}
	}




//[System.Web.Services.WebMethod]
//public static object InsertTimePunch(string description, string timePunchValue, string userTimeZone, string userLocalTimeValue, string timesheetUserId, string organizationId, string organizationEventId)
//{
//    try
//    {
//        using (var dc = new CrowdReliefDBDataContext())
//        {
//            Guid userId = Guid.Empty;
//            Guid orgId = Guid.Empty;
//            Guid orgEventId = Guid.Empty;

//            if (!Guid.TryParse(timesheetUserId, out userId))
//                return new { success = false, message = "Invalid user id." };

//            if (!Guid.TryParse(organizationId, out orgId))
//                return new { success = false, message = "Invalid organization id." };

//            if (!Guid.TryParse(organizationEventId, out orgEventId))
//                return new { success = false, message = "Invalid organizationEvent id." };

//            DateTime punchDateTime;
//            if (!DateTime.TryParse(timePunchValue, out punchDateTime))
//                punchDateTime = DateTime.Now;

//            DateTime createdOn;
//            if (!DateTime.TryParse(userLocalTimeValue, out createdOn))
//                createdOn = DateTime.Now;

//            var timesheet = new Timesheet
//            {
//                TimesheetId = Guid.NewGuid(),
//                OrganizationId = orgId,
//                OrganizationEventId = orgEventId,
//                UserId = userId,
//                TimePunch = punchDateTime,
//                TimeIn = punchDateTime,
//                TimeOut = punchDateTime,
//                CreatedOn = createdOn,
//                Description = description,
//                TimeZone = userTimeZone,
//                IsDeleted = false
//            };

//            dc.Timesheets.InsertOnSubmit(timesheet);
//            dc.SubmitChanges();

//            return new { success = true };
//        }
//    }
//    catch (Exception ex)
//    {
//        // Consider server-side logging here instead of exposing message
//        return new { success = false, message = ex.Message };
//    }
//}
}