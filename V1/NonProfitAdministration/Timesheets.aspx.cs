using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Globalization;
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
public partial class V1_NonProfitAdministration_Timesheets : BaseWebForm
{
	public string _logo;
	public string _teamName;
	public string _teamSquareLogo;
	public string _teamDescription;
	public string _pageName;
	public string _organizationId
	{
		get { return ViewState["_organizationId"] as string ?? string.Empty; }
		set { ViewState["_organizationId"] = value; }
	}
	public string _nonProfitDropDown;
	public string _coverImage
	{
		get { return ViewState["_coverImage"] as string ?? string.Empty; }
		set { ViewState["_coverImage"] = value; }
	}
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
			_organizationId = organizationId;  // ← add this line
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

			BindDeployments(organizationId);
		}

	}
	

	protected void ddlOrgFilter_SelectedIndexChanged(object sender, EventArgs e)
	{
		ucTeamHeader.CoverImage = _coverImage;
		BindDeployments(_organizationId);
	}

private void BindDeployments(string organizationId)
{
    CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
    decimal defaultRate = 31.80m;

    // Bind the filter dropdown
    BindOrgFilter(organizationId);

    // Determine which org IDs to include based on filter selection
    string selectedFilterId = pnlOrgFilter.Visible ? ddlOrgFilter.SelectedValue : organizationId;
    var orgIds = GetOrganizationIds(organizationId, selectedFilterId);
    var orgGuids = orgIds.Select(id => (Guid?)new Guid(id)).ToList();

    // Rate lookup across all relevant orgs
    var userDeploymentRates = (from cp in dc.ClaimedPositions
                               join op in dc.OpenPositions on cp.OrganizationEventPositionId equals op.OrganizationEventPositionId
                               join oe in dc.OrganizationEvents on op.OrganizationEventId equals oe.OrganizationEventId
                               where orgGuids.Contains(cp.OrganizationId)
                               select new
                               {
                                   cp.UserId,
                                   OrganizationEventId = (Guid?)oe.OrganizationEventId,
                                   Rate = op.VolunteerHourlyRate ?? oe.VolunteerHourlyRate
                               }).ToList();

    var rateLookup = userDeploymentRates
        .Where(r => r.OrganizationEventId.HasValue)
        .GroupBy(r => Tuple.Create(r.UserId, r.OrganizationEventId.Value))
        .ToDictionary(g => g.Key, g => g.Max(r => r.Rate));

    var deploymentRates = (from oe in dc.OrganizationEvents
                           where orgGuids.Contains(oe.OrganizationId)
                           select new { oe.OrganizationEventId, oe.VolunteerHourlyRate })
                          .ToDictionary(x => x.OrganizationEventId, x => x.VolunteerHourlyRate);

    var punches = (from t in dc.Timesheets
                   join p in dc.Profiles on t.UserId equals p.UserId
                   where orgGuids.Contains(t.OrganizationId) && t.TimePunch.HasValue
                   select new
                   {
                       t.UserId,
                       p.Firstname,
                       p.Lastname,
                       t.OrganizationEventId,
                       PunchDate = t.TimePunch.Value.Date,
                       TimePunch = t.TimePunch.Value
                   })
                   .ToList()
                   .GroupBy(x => new { x.UserId, x.TimePunch, x.OrganizationEventId })
                   .Select(g => g.First())
                   .ToList();

    var users = punches
        .GroupBy(p => new { p.UserId, p.Firstname, p.Lastname })
        .Select(g =>
        {
            var deploymentGroups = g.GroupBy(x => x.PunchDate).ToList();
            double totalHours = 0;
            decimal totalImpact = 0;

            foreach (var dayGroup in deploymentGroups)
            {
                var sorted = dayGroup.OrderBy(x => x.TimePunch).ToList();
                double dayHours = 0;

                for (int i = 0; i < sorted.Count; i += 2)
                {
                    var punchIn = sorted[i].TimePunch;
                    if (i + 1 < sorted.Count)
                    {
                        var punchOut = sorted[i + 1].TimePunch;
                        var duration = (punchOut - punchIn).TotalHours;
                        if (duration > 0 && duration <= 24)
                            dayHours += duration;
                    }
                    else
                    {
                        var defaultPunchOut = punchIn.AddHours(8);
                        var midnight = punchIn.Date.AddDays(1);
                        if (defaultPunchOut > midnight) defaultPunchOut = midnight;
                        dayHours += (defaultPunchOut - punchIn).TotalHours;
                    }
                }

                totalHours += dayHours;

                var orgEventId = dayGroup
                    .Select(x => x.OrganizationEventId)
                    .FirstOrDefault(x => x.HasValue);

                if (orgEventId.HasValue)
                {
                    var key = Tuple.Create(g.Key.UserId, orgEventId.Value);
                    decimal? positionRate = rateLookup.ContainsKey(key) ? rateLookup[key] : (decimal?)null;
                    decimal? deploymentRate = deploymentRates.ContainsKey(orgEventId.Value) ? deploymentRates[orgEventId.Value] : (decimal?)null;
                    decimal effectiveRate = positionRate ?? deploymentRate ?? defaultRate;
                    totalImpact += (decimal)dayHours * effectiveRate;
                }
                else
                {
                    totalImpact += (decimal)dayHours * defaultRate;
                }
            }

            bool hasClockingIssue = deploymentGroups.Any(dg => dg.Count() % 2 != 0);

            return new
            {
                g.Key.UserId,
                g.Key.Firstname,
                g.Key.Lastname,
                HasClockingIssue = hasClockingIssue,
                TotalDeployments = g.Select(x => x.OrganizationEventId).Distinct().Count(),
                TotalDays = g.Select(x => x.PunchDate).Distinct().Count(),
                TotalHours = Math.Round(totalHours, 2),
                TotalImpact = Math.Round(totalImpact, 2)
            };
        })
        .OrderBy(x => x.Lastname)
        .ThenBy(x => x.Firstname)
        .ToList();

    gvTeamTimeList.DataSource = users;
    gvTeamTimeList.DataBind();

    if (gvTeamTimeList.Rows.Count > 0)
        gvTeamTimeList.HeaderRow.TableSection = TableRowSection.TableHeader;

    // Use the combined org list for the impact summary
    var impact = TeamImpactCalculator.Calculate(organizationId, orgIds);
    CultureInfo culture = new CultureInfo("en-US");
    lblContributingMembers.Text = impact.TotalVolunteers.ToString();
    lblTotalDeployments.Text = impact.TotalDeployments.ToString();
    lblTotalDays.Text = impact.TotalDays.ToString("N0");
    lblHours.Text = string.Format(culture, "{0:N0}", impact.TotalHours);
    lblOffset.Text = string.Format(culture, "{0:C}", impact.TotalImpact);
}








	//private void BindDeployments(string organizationId)
	//{
	//	CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
	//	decimal defaultRate = 31.80m;

	//	// Get the rate for each user+deployment combination
	//	// Fallback: OpenPosition.VolunteerHourlyRate → OrganizationEvent.VolunteerHourlyRate → $31.80
	//	var userDeploymentRates = (from cp in dc.ClaimedPositions
	//							   join op in dc.OpenPositions on cp.OrganizationEventPositionId equals op.OrganizationEventPositionId
	//							   join oe in dc.OrganizationEvents on op.OrganizationEventId equals oe.OrganizationEventId
	//							   where cp.OrganizationId == new Guid(organizationId)
	//							   select new
	//							   {
	//								   cp.UserId,
	//								   OrganizationEventId = (Guid?)oe.OrganizationEventId,
	//								   Rate = op.VolunteerHourlyRate ?? oe.VolunteerHourlyRate
	//							   }).ToList();

	//	// Build a lookup: (UserId, OrganizationEventId) → best rate
	//	var rateLookup = userDeploymentRates
	//		.Where(r => r.OrganizationEventId.HasValue)
	//		.GroupBy(r => Tuple.Create(r.UserId, r.OrganizationEventId.Value))
	//		.ToDictionary(
	//			g => g.Key,
	//			g => g.Max(r => r.Rate)
	//		);

	//	// Deployment-level default rates for fallback
	//	var deploymentRates = (from oe in dc.OrganizationEvents
	//						   where oe.OrganizationId == new Guid(organizationId)
	//						   select new { oe.OrganizationEventId, oe.VolunteerHourlyRate })
	//						  .ToDictionary(x => x.OrganizationEventId, x => x.VolunteerHourlyRate);

	//	// Fetch all punches for the org, then deduplicate on (UserId, TimePunch, OrganizationEventId)
	//	// to handle duplicate timesheet rows before pairing in/out punches
	//	var punches = (from t in dc.Timesheets
	//				   join p in dc.Profiles on t.UserId equals p.UserId
	//				   where t.OrganizationId == new Guid(organizationId)
	//						 && t.TimePunch.HasValue
	//				   select new
	//				   {
	//					   t.UserId,
	//					   p.Firstname,
	//					   p.Lastname,
	//					   t.OrganizationEventId,
	//					   PunchDate = t.TimePunch.Value.Date,
	//					   TimePunch = t.TimePunch.Value
	//				   })
	//				   .ToList()
	//				   // Deduplicate: same user, same punch time, same event
	//				   .GroupBy(x => new { x.UserId, x.TimePunch, x.OrganizationEventId })
	//				   .Select(g => g.First())
	//				   .ToList();

	//	var users = punches
	//		.GroupBy(p => new { p.UserId, p.Firstname, p.Lastname })
	//		.Select(g =>
	//		{
	//			// Group by date only (not OrganizationEventId) so in/out pairs
	//			// are matched correctly regardless of position assignment
	//			var deploymentGroups = g.GroupBy(x => x.PunchDate).ToList();

	//			double totalHours = 0;
	//			decimal totalImpact = 0;

	//			foreach (var dayGroup in deploymentGroups)
	//			{
	//				var sorted = dayGroup.OrderBy(x => x.TimePunch).ToList();
	//				double dayHours = 0;

	//				for (int i = 0; i < sorted.Count; i += 2)
	//				{
	//					var punchIn = sorted[i].TimePunch;
	//					if (i + 1 < sorted.Count)
	//					{
	//						var punchOut = sorted[i + 1].TimePunch;
	//						var duration = (punchOut - punchIn).TotalHours;
	//						if (duration > 0 && duration <= 24)
	//							dayHours += duration;
	//					}
	//					else
	//					{
	//						var defaultPunchOut = punchIn.AddHours(8);
	//						var midnight = punchIn.Date.AddDays(1);
	//						if (defaultPunchOut > midnight)
	//							defaultPunchOut = midnight;
	//						dayHours += (defaultPunchOut - punchIn).TotalHours;
	//					}
	//				}

	//				totalHours += dayHours;

	//				// Rate lookup: pick first non-null OrganizationEventId from the day's punches
	//				// Fallback: position rate → deployment rate → $31.80
	//				var orgEventId = dayGroup
	//					.Select(x => x.OrganizationEventId)
	//					.FirstOrDefault(x => x.HasValue);

	//				if (orgEventId.HasValue)
	//				{
	//					var key = Tuple.Create(g.Key.UserId, orgEventId.Value);
	//					decimal? positionRate = rateLookup.ContainsKey(key) ? rateLookup[key] : (decimal?)null;
	//					decimal? deploymentRate = deploymentRates.ContainsKey(orgEventId.Value) ? deploymentRates[orgEventId.Value] : (decimal?)null;
	//					decimal effectiveRate = positionRate ?? deploymentRate ?? defaultRate;
	//					totalImpact += (decimal)dayHours * effectiveRate;
	//				}
	//				else
	//				{
	//					totalImpact += (decimal)dayHours * defaultRate;
	//				}
	//			}

	//			bool hasClockingIssue = deploymentGroups.Any(dg => dg.Count() % 2 != 0);	
	//			return new
	//			{
	//				g.Key.UserId,
	//				g.Key.Firstname,
	//				g.Key.Lastname,
	//				HasClockingIssue = hasClockingIssue,
	//				TotalDeployments = g.Select(x => x.OrganizationEventId).Distinct().Count(),
	//				TotalDays = g.Select(x => x.PunchDate).Distinct().Count(),
	//				TotalHours = Math.Round(totalHours, 2),
	//				TotalImpact = Math.Round(totalImpact, 2)
	//			};
	//		})
	//		.OrderBy(x => x.Lastname)
	//		.ThenBy(x => x.Firstname)
	//		.ToList();

	//	gvTeamTimeList.DataSource = users;
	//	gvTeamTimeList.DataBind();

	//	if (gvTeamTimeList.Rows.Count > 0)
	//	{
	//		gvTeamTimeList.HeaderRow.TableSection = TableRowSection.TableHeader;
	//	}

	//	var impact = TeamImpactCalculator.Calculate(organizationId);
	//	CultureInfo culture = new CultureInfo("en-US");
	//	lblContributingMembers.Text = impact.TotalVolunteers.ToString();
	//	lblTotalDeployments.Text = impact.TotalDeployments.ToString();
	//	lblTotalDays.Text = impact.TotalDays.ToString("N0");
	//	lblHours.Text = string.Format(culture, "{0:N0}", impact.TotalHours);
	//	lblOffset.Text = string.Format(culture, "{0:C}", impact.TotalImpact);
	//}


		private List<string> GetOrganizationIds(string organizationId, string selectedFilterId)
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var orgGuid = new Guid(organizationId);

		// Get all child organization IDs
		var childIds = dc.Organizations
			.Where(o => o.ParentOrganizationId == orgGuid)
			.Select(o => o.OrganizationId.ToString())
			.ToList();

		// If a specific org is selected in the filter, use only that one
		if (!string.IsNullOrEmpty(selectedFilterId) && selectedFilterId != organizationId)
			return new List<string> { selectedFilterId };

		// Otherwise return parent + all children
		var allIds = new List<string> { organizationId };
		allIds.AddRange(childIds);
		return allIds;
	}

	private void BindOrgFilter(string organizationId)
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var orgGuid = new Guid(organizationId);

		var parentOrg = dc.Organizations
			.Where(o => o.OrganizationId == orgGuid)
			.Select(o => new { o.OrganizationId, o.Name })
			.FirstOrDefault();

		var childOrgs = dc.Organizations
			.Where(o => o.ParentOrganizationId == orgGuid)
			.Select(o => new { o.OrganizationId, o.Name })
			.OrderBy(o => o.Name)
			.ToList();

		if (!childOrgs.Any())
		{
			pnlOrgFilter.Visible = false;
			pnlChildOrgs.Visible = false;
			return;
		}

		// Show child org quick links
		pnlChildOrgs.Visible = true;
		rptChildOrgs.DataSource = childOrgs;
		rptChildOrgs.DataBind();

		// Build dropdown: "All Organizations" + parent + each child
		var items = new List<object>();
		items.Add(new { OrganizationId = organizationId, Name = "All Organizations (Combined)" });
		if (parentOrg != null)
			items.Add(new { OrganizationId = parentOrg.OrganizationId.ToString(), Name = parentOrg.Name + " (Parent Only)" });
		items.AddRange(childOrgs.Select(c => new { OrganizationId = c.OrganizationId.ToString(), Name = c.Name }));

		ddlOrgFilter.DataSource = items;
		ddlOrgFilter.DataTextField = "Name";
		ddlOrgFilter.DataValueField = "OrganizationId";

		// Preserve selection across postbacks
		if (!IsPostBack)
			ddlOrgFilter.DataBind();
		else
		{
			string currentVal = ddlOrgFilter.SelectedValue;
			ddlOrgFilter.DataBind();
			if (!string.IsNullOrEmpty(currentVal))
			{
				var item = ddlOrgFilter.Items.FindByValue(currentVal);
				if (item != null) item.Selected = true;
			}
		}

		pnlOrgFilter.Visible = true;
	}







	//private void BindDeployments(string organizationId)
	//{
	//	CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
	//	decimal defaultRate = 31.80m;

	//	// Get the rate for each user+deployment combination
	//	// Fallback: OpenPosition.VolunteerHourlyRate → OrganizationEvent.VolunteerHourlyRate → $31.80
	//	var userDeploymentRates = (from cp in dc.ClaimedPositions
	//							   join op in dc.OpenPositions on cp.OrganizationEventPositionId equals op.OrganizationEventPositionId
	//							   join oe in dc.OrganizationEvents on op.OrganizationEventId equals oe.OrganizationEventId
	//							   where cp.OrganizationId == new Guid(organizationId)
	//							   select new
	//							   {
	//								   cp.UserId,
	//								   OrganizationEventId = (Guid?)oe.OrganizationEventId,
	//								   Rate = op.VolunteerHourlyRate ?? oe.VolunteerHourlyRate
	//							   }).ToList();

	//	// Build a lookup: (UserId, OrganizationEventId) → best rate
	//	var rateLookup = userDeploymentRates
	//		.Where(r => r.OrganizationEventId.HasValue)
	//		.GroupBy(r => Tuple.Create(r.UserId, r.OrganizationEventId.Value))
	//		.ToDictionary(
	//			g => g.Key,
	//			g => g.Max(r => r.Rate)
	//		);

	//	// Deployment-level default rates for fallback
	//	var deploymentRates = (from oe in dc.OrganizationEvents
	//						   where oe.OrganizationId == new Guid(organizationId)
	//						   select new { oe.OrganizationEventId, oe.VolunteerHourlyRate })
	//						  .ToDictionary(x => x.OrganizationEventId, x => x.VolunteerHourlyRate);

	//	//var punches = (from t in dc.Timesheets
	//	//			   join p in dc.Profiles on t.UserId equals p.UserId
	//	//			   where t.OrganizationId == new Guid(organizationId)
	//	//					 && t.TimePunch.HasValue
	//	//			   select new
	//	//			   {
	//	//				   t.UserId,
	//	//				   p.Firstname,
	//	//				   p.Lastname,
	//	//				   t.OrganizationEventId,
	//	//				   PunchDate = t.TimePunch.Value.Date,
	//	//				   TimePunch = t.TimePunch.Value
	//	//			   }).ToList();


	//	var punches = (from t in dc.Timesheets
 //              join p in dc.Profiles on t.UserId equals p.UserId
 //              where t.OrganizationId == new Guid(organizationId)
 //                    && t.TimePunch.HasValue
 //              select new
 //              {
 //                  t.UserId,
 //                  p.Firstname,
 //                  p.Lastname,
 //                  t.OrganizationEventId,
 //                  PunchDate = t.TimePunch.Value.Date,
 //                  TimePunch = t.TimePunch.Value
 //              })
 //              .ToList()
 //              // Deduplicate: same user, same punch time, same event
 //              .GroupBy(x => new { x.UserId, x.TimePunch, x.OrganizationEventId })
 //              .Select(g => g.First())
 //              .ToList();

	//	var users = punches
	//		.GroupBy(p => new { p.UserId, p.Firstname, p.Lastname })
	//		.Select(g =>
	//		{
	//			var deploymentGroups = g.GroupBy(x => new { x.OrganizationEventId, x.PunchDate }).ToList();

	//			double totalHours = 0;
	//			decimal totalImpact = 0;

	//			foreach (var dayGroup in deploymentGroups)
	//			{
	//				var sorted = dayGroup.OrderBy(x => x.TimePunch).ToList();
	//				double dayHours = 0;

	//				for (int i = 0; i < sorted.Count; i += 2)
	//				{
	//					var punchIn = sorted[i].TimePunch;
	//					if (i + 1 < sorted.Count)
	//					{
	//						var punchOut = sorted[i + 1].TimePunch;
	//						var duration = (punchOut - punchIn).TotalHours;
	//						if (duration > 0 && duration <= 24)
	//							dayHours += duration;
	//					}
	//					else
	//					{
	//						var defaultPunchOut = punchIn.AddHours(8);
	//						var midnight = punchIn.Date.AddDays(1);
	//						if (defaultPunchOut > midnight)
	//							defaultPunchOut = midnight;
	//						dayHours += (defaultPunchOut - punchIn).TotalHours;
	//					}
	//				}

	//				totalHours += dayHours;

	//				// Determine rate: position rate → deployment rate → default
	//				var orgEventId = dayGroup.Key.OrganizationEventId;
	//				if (orgEventId.HasValue)
	//				{
	//					var key = Tuple.Create(g.Key.UserId, orgEventId.Value);
	//					decimal? positionRate = null;
	//					if (rateLookup.ContainsKey(key))
	//						positionRate = rateLookup[key];

	//					decimal? deploymentRate = null;
	//					if (deploymentRates.ContainsKey(orgEventId.Value))
	//						deploymentRate = deploymentRates[orgEventId.Value];

	//					decimal effectiveRate = positionRate ?? deploymentRate ?? defaultRate;
	//					totalImpact += (decimal)dayHours * effectiveRate;
	//				}
	//				else
	//				{
	//					totalImpact += (decimal)dayHours * defaultRate;
	//				}
	//			}

	//			return new
	//			{
	//				g.Key.UserId,
	//				g.Key.Firstname,
	//				g.Key.Lastname,
	//				TotalDeployments = g.Select(x => x.OrganizationEventId).Distinct().Count(),
	//				TotalDays = g.Select(x => x.PunchDate).Distinct().Count(),
	//				TotalHours = Math.Round(totalHours, 2),
	//				TotalImpact = Math.Round(totalImpact, 2)
	//			};
	//		})
	//		.OrderBy(x => x.Lastname)
	//		.ThenBy(x => x.Firstname)
	//		.ToList();

	//	gvTeamTimeList.DataSource = users;
	//	gvTeamTimeList.DataBind();

	//	if (gvTeamTimeList.Rows.Count > 0)
	//	{
	//		gvTeamTimeList.HeaderRow.TableSection = TableRowSection.TableHeader;
	//	}

	//	var impact = TeamImpactCalculator.Calculate(organizationId);
	//	CultureInfo culture = new CultureInfo("en-US");
	//	lblContributingMembers.Text = impact.TotalVolunteers.ToString();
	//	lblTotalDeployments.Text = impact.TotalDeployments.ToString();
	//	lblTotalDays.Text = impact.TotalDays.ToString("N0");
	//	lblHours.Text = string.Format(culture, "{0:N0}", impact.TotalHours);
	//	lblOffset.Text = string.Format(culture, "{0:C}", impact.TotalImpact);
	//}



	//private void BindDeployments(string organizationId)
	//{
	//	CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

	//	var punches = (from t in dc.Timesheets
	//				   join p in dc.Profiles on t.UserId equals p.UserId
	//				   where t.OrganizationId == new Guid(organizationId)
	//						 && t.TimePunch.HasValue
	//				   select new
	//				   {
	//					   t.UserId,
	//					   p.Firstname,
	//					   p.Lastname,
	//					   t.OrganizationEventId,
	//					   PunchDate = t.TimePunch.Value.Date,
	//					   TimePunch = t.TimePunch.Value
	//				   }).ToList();

	//	var users = punches
	//		.GroupBy(p => new { p.UserId, p.Firstname, p.Lastname })
	//		.Select(g => new
	//		{
	//			g.Key.Firstname,
	//			g.Key.Lastname,
	//			TotalDeployments = g.Select(x => x.OrganizationEventId).Distinct().Count(),
	//			TotalDays = g.Select(x => x.PunchDate).Distinct().Count(),
	//			TotalHours = Math.Round(
	//				g.GroupBy(x => new { x.OrganizationEventId, x.PunchDate })
	//					.Sum(dayGroup =>
	//					{
	//						var sorted = dayGroup.OrderBy(x => x.TimePunch).ToList();
	//						double hours = 0;
	//						for (int i = 0; i < sorted.Count; i += 2)
	//						{
	//							var punchIn = sorted[i].TimePunch;
	//							if (i + 1 < sorted.Count)
	//							{
	//								var punchOut = sorted[i + 1].TimePunch;
	//								var duration = (punchOut - punchIn).TotalHours;
	//								// Cap at 24 hours to prevent bad data
	//								if (duration > 0 && duration <= 24)
	//									hours += duration;
	//							}
	//							else
	//							{
	//								var defaultPunchOut = punchIn.AddHours(8);
	//								var midnight = punchIn.Date.AddDays(1);
	//								if (defaultPunchOut > midnight)
	//									defaultPunchOut = midnight;
	//								hours += (defaultPunchOut - punchIn).TotalHours;
	//							}
	//						}
	//						return hours;
	//					}), 2)
	//		})
	//		.OrderBy(x => x.Lastname)
	//		.ThenBy(x => x.Firstname)
	//		.ToList();

	//			gvTeamTimeList.DataSource = users;
	//			gvTeamTimeList.DataBind();

	//			if (gvTeamTimeList.Rows.Count > 0)
	//			{
	//				gvTeamTimeList.HeaderRow.TableSection = TableRowSection.TableHeader;
	//			}
				
	//		int totalVolunteers = users.Count;
	//		int totalDeployments = punches.Select(x => x.OrganizationEventId).Distinct().Count();
	//		double totalHours = users.Sum(x => x.TotalHours);
	//		decimal hourlyRate = 31.80m; // or whatever rate you use
	//		decimal potentialOffset = (decimal)totalHours * hourlyRate;

	//		lblContributingMembers.Text = totalVolunteers.ToString();
	//		lblTotalDeployments.Text = totalDeployments.ToString();
	//		lblHours.Text = totalHours.ToString("N0");
	//		lblOffset.Text = potentialOffset.ToString("C");
	//}


	//[WebMethod]
	//public static object DeleteTimesheet(string timesheetId)
	//{
	//	try
	//	{
	//		// Example: Update your DB to set isdeleted = true for the given timesheetId
	//		using (var dc = new CrowdReliefDBDataContext())
	//		{
	//			var ts = dc.Timesheets.FirstOrDefault(t => t.TimesheetId == new Guid(timesheetId));
	//			if (ts == null)
	//				return new { success = false, message = "Timesheet not found." };

	//			ts.IsDeleted = true;
	//			dc.SubmitChanges();
	//		}
	//		return new { success = true };
	//	}
	//	catch (Exception ex)
	//	{
	//		return new { success = false, message = ex.Message };
	//	}
	//}

	//[WebMethod]
	//public static object ApproveTimesheet(string timesheetId)
	//{
	//	try
	//	{
	//		using (var dc = new CrowdReliefDBDataContext())
	//		{
	//			var timesheet = dc.Timesheets.FirstOrDefault(t => t.TimesheetId == new Guid(timesheetId));
	//			if (timesheet == null)
	//				return new { success = false, message = "Timesheet not found." };

	//			// Update the timesheet record
	//			timesheet.IsApproved = true;
	//			timesheet.ApprovedBy = (Guid)Membership.GetUser(HttpContext.Current.User.Identity.Name).ProviderUserKey; // Replace with your method to get the signed-in user's GUID
	//			timesheet.ApprovedOn = DateTime.Now;

	//			dc.SubmitChanges();
	//		}

	//		return new { success = true };
	//	}
	//	catch (Exception ex)
	//	{
	//		return new { success = false, message = ex.Message };
	//	}
	//}



	//[WebMethod]
	//public static List<object> SearchUsers(string searchTerm, string organizationId)
	//{
	//	using (var dc = new CrowdReliefDBDataContext())
	//	{
	//		return dc.UserOrganizations
	//				 .Join(dc.Profiles,
	//					   uo => uo.UserId,
	//					   p => p.UserId,
	//					   (uo, p) => new { uo, p })
	//				 .Join(dc.aspnet_Memberships,
	//					   joined => joined.uo.UserId,
	//					   m => m.UserId,
	//					   (joined, m) => new { joined.uo, joined.p, m })
	//				 .Where(joined => joined.uo.OrganizationId == new Guid(organizationId) &&
	//								  (joined.p.Firstname.Contains(searchTerm) || joined.p.Lastname.Contains(searchTerm)) &&
	//								  joined.m.IsLockedOut == false &&
	//								  joined.m.IsApproved == true)
	//				 .Select(joined => new { FullName = joined.p.Firstname + " " + joined.p.Lastname, UserId = joined.uo.UserId })
	//				 .ToList<object>();
	//	}
	//}


	//[WebMethod]
	//public static List<object> GetPositions(string organizationId)
	//{
	//	using (var dc = new CrowdReliefDBDataContext())
	//	{
	//		return dc.Positions
	//				 .Where(p => p.OrganizationId == new Guid(organizationId))
	//				 .OrderBy(o => o.Name)
	//				 .Select(p => new { p.Name, p.PositionId })
	//				 .ToList<object>();
	//	}
	//}

	//[WebMethod]
	//public static object AddTimesheet(string organizationEventId, string organizationId, string userId, string positionId, string description, string deploymentDate, string arrivalTime, string departureTime)
	//{
	//	try
	//	{
	//		using (var dc = new CrowdReliefDBDataContext())
	//		{
	//			Guid userOrganizationEventId = Guid.NewGuid();
	//			UserOrganizationEvent userOrganizationEvent = new UserOrganizationEvent();
	//			userOrganizationEvent.UserOrganizationEventId = userOrganizationEventId;
	//			userOrganizationEvent.UserId = new Guid(userId);
	//			userOrganizationEvent.OrganizationEventId = new Guid(organizationEventId);
	//			userOrganizationEvent.CreatedOn = DateTime.Now;
	//			dc.UserOrganizationEvents.InsertOnSubmit(userOrganizationEvent);
	//			dc.SubmitChanges();

	//			// Insert into Timesheet
	//			var timesheet = new Timesheet
	//			{
	//				TimesheetId = Guid.NewGuid(),
	//				UserId = new Guid(userId),
	//				OrganizationId = new Guid(organizationId),
	//				UserOrganizationEventId = userOrganizationEventId,
	//				Description = description,
	//				TimeIn = DateTime.Parse(deploymentDate + " " + arrivalTime),
	//				TimeOut = DateTime.Parse(deploymentDate + " " + departureTime),
	//				CreatedOn = DateTime.Now
	//			};
	//			dc.Timesheets.InsertOnSubmit(timesheet);
	//			dc.SubmitChanges();

	//			// Return success
	//			return new
	//			{
	//				success = true,
	//				newRecordHtml = "<div class='user-detail'><strong>" + timesheet.Description + "</strong></div>"
	//			};
	//		}
	//	}
	//	catch (Exception ex)
	//	{
	//		return new { success = false, message = ex.Message };
	//	}
	//}

	//[WebMethod]
	//public static object UpdateTimesheet(string userId, string timeIn, string timeOut)
	//{
	//	try
	//	{
	//		using (var dc = new CrowdReliefDBDataContext())
	//		{
	//			var timesheet = dc.Timesheets.SingleOrDefault(ts => ts.UserId == new Guid(userId));
	//			if (timesheet != null)
	//			{
	//				timesheet.TimeIn = DateTime.Parse(timeIn);
	//				timesheet.TimeOut = DateTime.Parse(timeOut);
	//				dc.SubmitChanges();
	//			}
	//		}

	//		return new { success = true };
	//	}
	//	catch (Exception ex)
	//	{
	//		// Log the exception as needed
	//		return new { success = false, message = ex.Message };
	//	}
	//}


	//[WebMethod]
	//public static object UpdateTimeOut(string timesheetId, string timeIn, int hours)
	//{
	//	try
	//	{
	//		using (var dc = new CrowdReliefDBDataContext())
	//		{
	//			// Find the timesheet by TimesheetId
	//			var timesheet = dc.Timesheets.SingleOrDefault(ts => ts.TimesheetId == new Guid(timesheetId));
	//			if (timesheet != null)
	//			{
	//				DateTime timeInDate = DateTime.Parse(timeIn);
	//				DateTime timeOut = timeInDate.AddHours(hours);

	//				// Ensure TimeOut does not exceed midnight
	//				if (timeOut.Date > timeInDate.Date)
	//				{
	//					timeOut = timeInDate.Date.AddDays(1).AddTicks(-1); // Set to 11:59:59 PM
	//				}

	//				timesheet.TimeOut = timeOut;
	//				dc.SubmitChanges();

	//				// Calculate TotalTime
	//				var totalTime = timesheet.TimeOut.HasValue
	//					? (timesheet.TimeOut.Value - timesheet.TimeIn).TotalHours.ToString("0.00")
	//					: "0";

	//				// Return updated values
	//				return new
	//				{
	//					success = true,
	//					timeOutDisplay = timesheet.TimeOut.HasValue
	//						? timesheet.TimeOut.Value.ToString("M/d/yyyy h:mm tt")
	//						: "NA",
	//					totalTime = totalTime
	//				};
	//			}
	//			else
	//			{
	//				return new { success = false, message = "Timesheet not found." };
	//			}
	//		}
	//	}
	//	catch (Exception ex)
	//	{
	//		// Log the exception as needed
	//		return new { success = false, message = ex.Message };
	//	}
	//}



	// Helper method to format TimeSpan as hours:minutes
	private string FormatTimeSpan(TimeSpan timeSpan)
	{
		int hours = (int)timeSpan.TotalHours;
		int minutes = timeSpan.Minutes;
		return string.Format("{0}:{1:D2}", hours, minutes); // Ensures two-digit minutes
	}
}