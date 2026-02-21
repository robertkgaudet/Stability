using Stability;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class V1_NonProfit_ActivityDashboard : BaseWebForm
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
	public string availableDates = string.Empty;
	public string teamCounts = string.Empty;
	public string urlFriendlyName = string.Empty;
	public string startDate = string.Empty;

	protected void Page_Load(object sender, EventArgs e)
	{
		ucTeamFooter.PageName = "activityPage";
		ucTeamHeader.PageName = "Team Impact Dashboard";

		#region HEADER PROPERTIES
		////////////////////////
		//BEGIN HEADER PROPERTIES
		////////////////////////

		urlFriendlyName = Request.QueryString["urlFriendlyName"];
		organizationId = Request.QueryString["organizationId"];
		string causePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["causePhotoFolder"].ToString();
		_coverImage = causePhotoFolder + "businesscoverimage.png";

		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		if (!String.IsNullOrEmpty(urlFriendlyName))
		{
			//Get and set the org id.
			var organizationIdCheck = (from o in dc.Organizations
									   where o.URLFriendlyName == urlFriendlyName
									   select new { o.OrganizationId }).Take(1).SingleOrDefault();

			if(organizationIdCheck != null)
			{ 
				if (organizationIdCheck.OrganizationId != Guid.Empty)
				{
					organizationId = organizationIdCheck.OrganizationId.ToString();
					// You can now use organizationId safely
				}
			}
		}

		ucActivityDashboard.OrganizationId = organizationId;
		var organization = (from o in dc.Organizations
							where o.OrganizationId == new Guid(organizationId)
							select new { o.Name, o.LogoSquare, o.Description, o.Logo, o.CoverImage, o.URLFriendlyName }).SingleOrDefault();

        string squareLogo = "/V1/Images/Logo-Placeholder.png";
        if (organization != null)
		{
			_teamName = organization.Name;
			imgLogo.ImageUrl = "/site/Images/Logos/" + organization.LogoSquare;
			imgDeployedCommunities.ImageUrl = "/site/Images/Logos/" + organization.LogoSquare;
			imgDeploymentsLogo.ImageUrl = "/site/Images/Logos/" + organization.LogoSquare;
			imgCard.ImageUrl = "/site/Images/Logos/" + organization.LogoSquare;
			if (User.Identity.IsAuthenticated)
			{
			}

			if (organization.CoverImage != null)
			{
				_coverImage = causePhotoFolder + organization.CoverImage;
			}

			ucTeamHeader.CoverImage = _coverImage;
			ucTeamHeader.TeamDescription = organization.Description;
			ucTeamHeader._teamTitle = organization.Name;
			ucTeamHeader.URLFriendlyPageName = organization.URLFriendlyName;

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
				bool isUserTeamAdministrator = IsUserTeamAdministrator(organizationId, Membership.GetUser().ProviderUserKey.ToString());

				bool isOwner = IsUserIdOwner(organizationId, Membership.GetUser().ProviderUserKey.ToString());

				if (isUserTeamAdministrator || isOwner)
				{
					hypNewDeployment.Visible = true;
					hypNewDeployment.NavigateUrl = "/V1/NonProfitAdministration/RespondToEvent.aspx?organizationId=" + organizationId;
				}
			}
		}

		////////////////////////
		//END HEADER PROPERTIES
		////////////////////////
		#endregion


		var organizationEvents = from oe in dc.OrganizationEvents
								 where oe.OrganizationId == new Guid(organizationId)
								 select new { oe.VolunteerHourlyRate, oe.OrganizationEventId };

		decimal? totalCauseVolunteerValue = 0;
		decimal? causeVolunteerValue = 0;
		int totalVolunteerHours = 0;

		// We're looping here to get the rate paid per deployment.
		foreach (var organizationEvent in organizationEvents)
		{
			var result = dc.GetTotalHoursByCause(organizationEvent.OrganizationEventId).FirstOrDefault();

			if (result != null && result.TotalHours.HasValue)
			{
				decimal parsedVolunteerHour = result.TotalHours.Value;
				decimal hourlyRate = organizationEvent.VolunteerHourlyRate ?? 0;

				totalVolunteerHours += Convert.ToInt32(Math.Floor(parsedVolunteerHour));
				causeVolunteerValue += parsedVolunteerHour * hourlyRate;
			}
		}


		if (causeVolunteerValue.HasValue)
		{
			// Round to 2 decimal places if not null
			causeVolunteerValue = Math.Round(causeVolunteerValue.Value, 2);
		}
		else
		{
			// Default to 0 if null
			causeVolunteerValue = 0;
		}

		CultureInfo culture = new CultureInfo("en-US");
		lblOffset.Text = string.Format(culture, "{0:C}", causeVolunteerValue);
		lblHours.Text = string.Format(culture, "{0:N0}", totalVolunteerHours);

		var totalVolunteers = (from org in dc.UserOrganizations
							   where org.OrganizationId == new Guid(organizationId)
							   && (org.Status == (int)RequestStatus.Approved
							   || org.Status == (int)RequestStatus.Pending)
							   select org).Distinct().Count();

		lblTeamCount.Text = totalVolunteers.ToString();

		var deployments = from org in dc.Organizations
						  join oe in dc.OrganizationEvents on org.OrganizationId equals oe.OrganizationId
						  join ev in dc.Events on oe.EventId equals ev.EventId
						  where oe.OrganizationId == new Guid(organizationId)
						  &&
						  ev.IsActive == true
						  &&
						  org.IsActive == true
						  &&
						  oe.IsActive == true
						  select org;

		lblCauseCount.Text = deployments.Count().ToString();

		var campaigns = from oe in dc.OrganizationEvents
						join ev in dc.Events on oe.EventId equals ev.EventId
						where oe.OrganizationId == new Guid(organizationId)
						select new { oe.OrganizationEventId, oe.URLFriendlyCampaignName, campaignName = oe.CampaignName, oe.EndDate, oe.BeginDate };

		rptActiveCampaigns.DataSource = campaigns.OrderByDescending(d => d.BeginDate).ToList();
		rptActiveCampaigns.DataBind();

		litStatesCounties.Text = CrowdRelief.Tools.GetImpactedStateCountyStringByTeam(new Guid(organizationId));

		LoadTeamCountGraph(organizationId);

		//var punches = (from t in dc.Timesheets
		//			   join uoe in dc.UserOrganizationEvents
		//				   on t.UserOrganizationEventId equals uoe.UserOrganizationEventId
		//			   join oe in dc.OrganizationEvents
		//				   on uoe.OrganizationEventId equals oe.OrganizationEventId
		//			   where oe.OrganizationId == new Guid(organizationId)
		//					 && t.TimePunch.HasValue
		//					 && t.UserOrganizationEventId.HasValue
		//			   select new
		//			   {
		//				   t.UserId,
		//				   t.UserOrganizationEventId,
		//				   oe.VolunteerHourlyRate,
		//				   PunchDate = t.TimePunch.Value.Date,
		//				   TimePunch = t.TimePunch.Value
		//			   }).ToList();

		var punches = (from t in dc.Timesheets
               where t.OrganizationId == new Guid(organizationId)
                     && t.TimePunch.HasValue
               select new
               {
                   t.UserId,
                   t.UserOrganizationEventId,
                   VolunteerHourlyRate = 30, // Fixed rate of $30 per hour
                   PunchDate = t.TimePunch.Value.Date,
                   TimePunch = t.TimePunch.Value
               }).ToList();

		int totalTeamMembers = punches
			.Select(p => p.UserId)
			.Distinct()
			.Count();

		lblContributingMembers.Text = totalTeamMembers.ToString();


	}

	public void LoadTeamCountGraph(string organizationId)
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		DateTime currentDate = DateTime.Now;
		var startOfCurrentWeek = currentDate.AddDays(-(int)currentDate.DayOfWeek);
		var eightWeeksLater = startOfCurrentWeek.AddDays(7 * 5);

		var query = from ur in dc.UserAvailableDates
					join uo in dc.UserOrganizations on ur.UserId equals uo.UserId
					where ur.DateAvailable >= startOfCurrentWeek && ur.DateAvailable <= eightWeeksLater
					&& uo.OrganizationId == new Guid(organizationId) && (uo.Status== (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
                    group ur by new
					{
						WeekStart = ur.DateAvailable.AddDays(-(int)ur.DateAvailable.DayOfWeek)
					} into g
					select new
					{
						WeekStart = g.Key.WeekStart,
						UserCount = g.Select(ur => ur.UserId).Distinct().Count()
					};

		var result = query.ToList();

		List<string> weekStarts = new List<string>();
		List<int> userCounts = new List<int>();

		foreach (var item in result)
		{
			weekStarts.Add(String.Format("\"{0}\"",
				item.WeekStart.ToString("MMMM dd")));
			userCounts.Add(item.UserCount);
		}

		string weekStartsString = String.Join(", ", weekStarts);
		string userCountsString = String.Join(", ", userCounts);

		availableDates = weekStartsString;
		teamCounts = userCountsString;
	}

	protected void rptActiveCampaigns_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
	{
		CultureInfo culture = new CultureInfo("en-US");
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			RepeaterItem dataItem = (RepeaterItem)e.Item;

			HyperLink hypCauseName = (HyperLink)e.Item.FindControl("hypCauseName");
			Label lblBeginDate = (Label)e.Item.FindControl("lblBeginDate");
			Label lblEndDate = (Label)e.Item.FindControl("lblEndDate");
			Label lblDeploymentLength = (Label)e.Item.FindControl("lblDeploymentLength"); 
			Label lblHours = (Label)e.Item.FindControl("lblHours");
			Label lblNumbers = (Label)e.Item.FindControl("lblNumbers");
			Label lblOffset = (Label)e.Item.FindControl("lblOffset"); 
			Label lblDays = (Label)e.Item.FindControl("lblDays");
			HtmlTableCell tdBeginDate = e.Item.FindControl("tdBeginDate") as HtmlTableCell;
			HtmlTableCell tdEndDate = e.Item.FindControl("tdEndDate") as HtmlTableCell;

			string campaignName = (string)DataBinder.Eval(dataItem.DataItem, "campaignName");
			string URLFriendlyCampaignName = (string)DataBinder.Eval(dataItem.DataItem, "URLFriendlyCampaignName");
			Guid organizationEventId = (Guid)DataBinder.Eval(dataItem.DataItem, "OrganizationEventId");

			TimeCalculatorService.TimeCalculationResult result = TimeCalculatorService.TimeCalculator.CalculateTimeSummary(organizationEventId);

			lblHours.Text = result.TotalHours.ToString("N2");
			lblNumbers.Text = result.NumberOfUsers.ToString(); ;
			lblOffset.Text = result.TotalValue.ToString("C");
			lblDays.Text = result.TotalDaysWithEntries.ToString();

			DateTime beginDate = DateTime.Now;
			if (DataBinder.Eval(dataItem.DataItem, "BeginDate") != null)
			{
				beginDate = (DateTime)DataBinder.Eval(dataItem.DataItem, "BeginDate");
				tdBeginDate.Attributes.Add("data-value", beginDate.ToString("yyyy-MM-dd"));
			}
			DateTime endDate = DateTime.Now;
			if (DataBinder.Eval(dataItem.DataItem, "EndDate") != null)
			{
				endDate = (DateTime)DataBinder.Eval(dataItem.DataItem, "EndDate");
				tdEndDate.Attributes.Add("data-value", endDate.ToString("yyyy-MM-dd"));
			}
			TimeSpan deploymentTimeSpan = new TimeSpan();
			int deploymentLength = 0;
			if (beginDate != null && endDate != null)
			{
				deploymentTimeSpan = endDate - beginDate;
				deploymentLength = deploymentTimeSpan.Days;
			}

			hypCauseName.Text = campaignName;
			hypCauseName.NavigateUrl = "~/Cause/" + URLFriendlyCampaignName;
			lblBeginDate.Text = beginDate.ToShortDateString();
			lblEndDate.Text = endDate.ToShortDateString();
			lblDeploymentLength.Text = String.Format(culture, "{0:N0}", deploymentLength);
		}
	}
}