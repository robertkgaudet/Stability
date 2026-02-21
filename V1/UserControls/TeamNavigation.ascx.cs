using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_UserControls_TeamNavigation : System.Web.UI.UserControl
{
    public string _pageName;
    public string _teamRolesActive;
    public string _todaysImpactPageActive;
    public string _teamName;
    public string _teamPageActive;
    public string _teamCalendarActive;
    public string _reportPageActive;
    public string _deploymentPageActive;
    public string _activityPageActive;
    public string _programsPageActive;
    public string _peoplePageActive;
    public string _websitePageActive;
    public string _ticketPageActive;
    public string _settingsPageActive;
    public string _supportPageActive;
    public string _skillsPageActive;
    public string _resourcesPageActive;
    public string _streamActive;
    public string _deploymentTeamActive;
	public string _teamBoardPageActive;
	public string _volunteerOpportunitiesActive;
	public string _teamManagement;
	public string organizationId;
	public string requestingOrganizationId;
	public string _teamMember;
	public string _caseManagement;
	public string _partnerPageActive;
	public bool isUserOnTeam = false;
	public string donationLink = string.Empty;
	public bool isTeamAdministrator = false;
	public bool isTeamOwner = false;
	public bool isTeamMember = false;
	public string urlFriendlyName = string.Empty;

	protected void Page_Load(object sender, EventArgs e)
	{
		string teamOwnerMessage = "Join This Team";
		if (!IsPostBack)
		{
			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
			// Ensure the user is signed in
			if (HttpContext.Current.User.Identity.IsAuthenticated)
			{
				Guid userId = new Guid(Membership.GetUser().ProviderUserKey.ToString());
				WaiverCheck(PageName, userId); //Redirect user to sign waivers.

				TeamRoles teamRoles = TeamRoleService.GetTeamRoles(userId, new Guid(organizationId), false);
				isTeamOwner = teamRoles.IsTeamOwner;
				isTeamAdministrator = teamRoles.IsTeamAdministrator;
				isTeamMember = teamRoles.IsTeamMember;

				Guid teamAdministratorRoleId = new Guid("E48E49D7-392B-4C3B-A53A-62B7B2537BBF");
				hypJoinTeam.NavigateUrl = "/V1/Profile/EditNonProfits.aspx?organizationId=" + organizationId;

				var isWebsiteActive = (from o in dc.Organizations
									   where o.OrganizationId == new Guid(organizationId)
									   select o.IsWebsiteActive).SingleOrDefault();

				//Do we show the website link?
				if ((isWebsiteActive != null && isWebsiteActive.Value == true) || HttpContext.Current.User.IsInRole("Administrator"))
				{
					// Show the "Open Website" hyperlink to all users
					liTeamWebsite.Visible = true;
					hypTeamWebsite.Enabled = true;
					hypTeamWebsite.Visible = true;
					litWebsiteAd.Visible = false;
				}
				else if (isTeamOwner || isTeamAdministrator)
				{
					// Show the advertisement to the owner
					liTeamWebsite.Visible = true;
					hypTeamWebsite.Enabled = false;
					hypTeamWebsite.Visible = true;
					litWebsiteAd.Visible = true;
					divWebsiteAd.Visible = true;
				}
				else
				{
					//Website is not paid or activated
					// Hide the feature for all other users
					liTeamWebsite.Visible = false;
				}

				//Is user on this team?
				var isOnTeamCheck = (from uo in dc.UserOrganizations
								 where uo.UserId == userId
								 && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
								 && uo.OrganizationId == new Guid(organizationId)
								 select uo).Take(1).SingleOrDefault();

				if(isOnTeamCheck != null)
				{
					isUserOnTeam = true;
				}

				//Set the navigation link properties
				if (isTeamOwner || isTeamAdministrator || HttpContext.Current.User.IsInRole("Administrator"))
				{
					//user is the owner or a team admin
					
					hypJoinTeam.Enabled = false;
					hypJoinTeam.Text = "<i class='fa fa-users'></i> " + (HttpContext.Current.User.IsInRole("Administrator") ? "Site Administrator" : isTeamOwner ? "You Own This Team" : isTeamAdministrator ? "You Are A Team Administrator" : "You Are On This Team");
					hypJoinTeam.CssClass = "btn btn-primary btn-block";
					teamOwnerMessage = HttpContext.Current.User.IsInRole("Administrator") ? "You have full permissions to all teams on the site." : isTeamOwner ? "As the team owner you have complete control over this page." : isTeamAdministrator ? "You are a team administrator and have most permissions to manage this page." : "You Are On This Team";

					hypTeamManagement.Visible = true;
					hypTeamManagement.Attributes["data-toggle"] = "tooltip";
					hypTeamManagement.Attributes["title"] = "View this team's TeamManagement";

					hypCaseManagement.Visible = true;
					hypCaseManagement.Attributes["data-toggle"] = "tooltip";
					hypCaseManagement.Attributes["title"] = "Case Management Portal";

					hypTeamManagement.Visible = true;
					hypCaseManagement.Visible = true;
					ulAdmin.Visible = true;
					divDeployment.Visible = true;
				}
				else if(isUserOnTeam)
				{
					//On Team..
					//Not a site admin, team admin or owner
					hypJoinTeam.Enabled = false;
					hypJoinTeam.Text = "<i class='fa fa-users'></i> You Are A Team Member";
					hypJoinTeam.CssClass = "btn btn-default btn-block";
					teamOwnerMessage = "You are a member of this team.";

					//Is user in case manager role and on this team?
					if (Roles.IsUserInRole("CaseManager"))
					{
						hypCaseManagement.Visible = true;
						hypCaseManagement.Attributes["data-toggle"] = "tooltip";
						hypCaseManagement.Attributes["title"] = "Case Management Portal";
					}
				}

				if(!isTeamOwner)
				{
					//Request partner feature for other page owners.
					//Is user a page owner? If so, are they this pages owner?
					//We need to know this so we can show the Partner Request Link.
					var isAnOrganizationOwnerButNotThisOne = (from o in dc.Organizations
															  where
															  o.OwnerId == userId //user on the page.
															  && o.OrganizationId != new Guid(organizationId) //Users page not equal the current organization.
															  select new { o.OrganizationId }).Take(1).SingleOrDefault();

//					hypTeamWebsite.Visible = true;
					if (isAnOrganizationOwnerButNotThisOne != null)
					{
						//Is user a page owner? If so, are they this pages owner?
						//We need to know this so we can show the Partner Request Link.
						//User is an owner of another team.
						hypPartner.Visible = true;
						divPartners.Visible = true;
						litPartnerMessage.Visible = true;
						requestingOrganizationId = isAnOrganizationOwnerButNotThisOne.OrganizationId.ToString();

						//users team.
						CheckPartnershipStatus(requestingOrganizationId, organizationId);
					}
				}
			}
			else
			{
				//Not signed in
				var isWebsiteActive = (from o in dc.Organizations
									   where o.OrganizationId == new Guid(organizationId)
									   select o.IsWebsiteActive).SingleOrDefault();

				if ((isWebsiteActive != null && isWebsiteActive.Value == true))
				{
					// Show the "Open Website" hyperlink to all users
					liTeamWebsite.Visible = true;
					hypTeamWebsite.Enabled = true;
					hypTeamWebsite.Visible = true;
					litWebsiteAd.Visible = false;
				}
				hypJoinTeam.NavigateUrl = "/V1/Register.aspx?organizationId=" + organizationId;
			}

			var organization = (from o in dc.Organizations
								where o.OrganizationId == new Guid(organizationId)
								select o).SingleOrDefault();
			if(organization != null)
			{
				hypActivity.NavigateUrl = "/Team/" + organization.URLFriendlyName;
				hypTodaysImpact.NavigateUrl = "/SituationReport/" + organization.URLFriendlyName + "/" + DateTime.Today.ToString("yyyy-MM-dd");
				hypGetHelp.NavigateUrl = "/GetHelp/" + organization.URLFriendlyName;
				string proxyWebsiteUrl = organization.ProxyWebsiteURL;
				urlFriendlyName = organization.URLFriendlyName;

				//Set the teams donation link.
				if (!String.IsNullOrEmpty(organization.DonationURL))
				{
					//The team has it's own donation link setup.
					hypDonate.NavigateUrl = organization.DonationURL;
				}
				else
				{
					//If user has setup their donation dashboard then show that link.

					var donationCamapaign = (from d in dc.DonationCampaigns
											 where d.OrganizationId == new Guid(organizationId)
											 select d).FirstOrDefault();

					if (donationCamapaign != null)
					{
						hypDonate.NavigateUrl = "/V1/NonProfit/Donation.aspx?organizationId=" + organizationId;
					}
					else
					{
						//If no donation campaign hide the donate button.
						hypDonate.Visible = false;
					}
				}

				bool hidTeamList = organization.HideTeamList != null ? (bool)organization.HideTeamList : false;
				bool respondToTickets = false;
				hypGetHelp.Visible = false;

				respondToTickets = organization.RespondToTickets != null ? (bool)organization.RespondToTickets : false;
				if (respondToTickets)
				{
					hypGetHelp.Visible = true;
					//hypTickets.Visible = true;
				}

				hypTeamBoard.Attributes["data-toggle"] = "tooltip";
				hypTeamBoard.Attributes["title"] = "View your team board";

				hypPeople.Attributes["data-toggle"] = "tooltip";
				hypPeople.Attributes["title"] = "View members of this team";

				hypPartnerOrganizations.Attributes["data-toggle"] = "tooltip";
				hypPartnerOrganizations.Attributes["title"] = "This teams partners organizations";

				hypTeamRoles.Attributes["data-toggle"] = "tooltip";
				hypTeamRoles.Attributes["title"] = "Enter your training portal";

				hypVolunteerOpenings.Attributes["data-toggle"] = "tooltip";
				hypVolunteerOpenings.Attributes["title"] = "Search this team's open positions";

				hypGetHelp.Attributes["data-toggle"] = "tooltip";
				hypGetHelp.Attributes["title"] = "Get help from this team";

				hypDonate.Attributes["data-toggle"] = "tooltip";
				hypDonate.Attributes["title"] = "Donate to this team";

				hypJoinTeam.Attributes["data-toggle"] = "tooltip";
				hypJoinTeam.Attributes["title"] = teamOwnerMessage;

				hypSkillsets.Attributes["data-toggle"] = "tooltip";
				hypSkillsets.Attributes["title"] = "View this team's skillsets";

				hypResources.Attributes["data-toggle"] = "tooltip";
				hypResources.Attributes["title"] = "View this team's equipment";

				hypStream.Attributes["data-toggle"] = "tooltip";
				hypStream.Attributes["title"] = "View this team's posts";

				hypDeployments.Attributes["data-toggle"] = "tooltip";
				hypDeployments.Attributes["title"] = "View this team's deployments";

				hypPrograms.Attributes["data-toggle"] = "tooltip";
				hypPrograms.Attributes["title"] = "View this team's programs";

				hypTeamCalendar.Attributes["data-toggle"] = "tooltip";
				hypTeamCalendar.Attributes["title"] = "View this team's calendar";

				hypTeamName.Attributes["data-toggle"] = "tooltip";
				hypTeamName.Attributes["title"] = "View details about this team";

				hypActivity.Attributes["data-toggle"] = "tooltip";
				hypActivity.Attributes["title"] = "View this teams overall impact";
				
				hypTodaysImpact.Attributes["data-toggle"] = "tooltip";
				hypTodaysImpact.Attributes["title"] = "View the metrics for this team today.";


				hypSupport.Attributes["data-toggle"] = "tooltip";
				hypSupport.Attributes["title"] = "Having problems? Request help here.";

				hypTeamWebsite.Attributes["data-toggle"] = "tooltip";
				hypTeamWebsite.Attributes["title"] = "Visit the team website.";

				hypCaseManagement.Attributes["data-toggle"] = "tooltip";
				hypCaseManagement.Attributes["title"] = "Case Manager Portal";

				//organizationId = Request.QueryString["organizationId"];
				hypStream.NavigateUrl = "/V1/NonProfit/Stream.aspx?organizationId=" + organizationId;
				hypTeamBoard.NavigateUrl = "/DeploymentBoard/" + urlFriendlyName + "/" + DateTime.Today.ToString("yyyy-MM-dd");
				hypTeamWebsite.NavigateUrl = String.IsNullOrEmpty(proxyWebsiteUrl) ? "/w/" + urlFriendlyName : proxyWebsiteUrl;
				hypVolunteerOpenings.NavigateUrl = "/Openings/" + urlFriendlyName;
				hypTeamRoles.NavigateUrl = "/V1/NonProfit/TeamRoles.aspx?organizationId=" + organizationId;
				hypPrograms.NavigateUrl = "/V1/NonProfit/Programs.aspx?organizationId=" + organizationId;
				hypDeployments.NavigateUrl = "/V1/NonProfit/Deployments.aspx?organizationId=" + organizationId;
				hypTeamName.NavigateUrl = "/V1/NonProfit/Default.aspx?organizationId=" + organizationId;
				hypTeamCalendar.NavigateUrl = "/V1/NonProfit/TeamAvailabilityCalendar.aspx?organizationId=" + organizationId;
				hypPeople.NavigateUrl = "/V1/NonProfit/People.aspx?organizationId=" + organizationId;
				hypSupport.NavigateUrl = "/V1/NonProfit/Support.aspx?organizationId=" + organizationId;
				hypSkillsets.NavigateUrl = "/V1/NonProfit/Skillsets.aspx?organizationId=" + organizationId;
				hypResources.NavigateUrl = "/V1/NonProfit/AvailableResources.aspx?organizationId=" + organizationId;
				//hypDeploymentTeam.NavigateUrl = "/V1/NonProfit/DeploymentTeams.aspx?organizationId=" + organizationId;
				hypTeamManagement.NavigateUrl = "/V1/NonProfitAdministration/TeamManagement.aspx?organizationId=" + organizationId;
				hypCaseManagement.NavigateUrl = "/V1/ListTickets.aspx?organizationId=" + organizationId;
				hypPartnerOrganizations.NavigateUrl = "/V1/NonProfit/TeamPartners.aspx?organizationId=" + organizationId;
				//hypRequest.NavigateUrl = "/V1/NonProfit/ReceivedRequests.aspx?organizationId=" + organizationId;

				switch (PageName)
				{
					case "teamBoard":
						_teamBoardPageActive = "class=\"active\"";
					break;
					case "volunteerOpportunities":
						_volunteerOpportunitiesActive = "class=\"active\"";
						break;
					case "caseManagement":
						_caseManagement = "class=\"active\"";
						break;
					case "partnerOrganizations":
						_partnerPageActive = "class=\"active\"";
						break;
					case "teamManagement":
						_teamManagement = "class=\"active\"";
						break;
					case "teamRolesActive":
						_teamRolesActive = "class=\"active\"";
						break;
					case "streamPage":
						_streamActive = "class=\"active\"";
						break;
					case "deploymentTeamPage":
						_deploymentTeamActive = "class=\"active\"";
						break;
					case "skillsetsPage":
						_skillsPageActive = "class=\"active\"";
						break;
					case "availableResourcesPage":
						_resourcesPageActive = "class=\"active\"";
						break;
					case "teamCalendarPage":
						_teamCalendarActive = "class=\"active\"";
						break;
					case "teamPage":
						_teamPageActive = "class=\"active\"";
						break;
					case "reportPage":
						_reportPageActive = "class=\"active\"";
						break;
					case "deploymentPage":
						_deploymentPageActive = "class=\"active\"";
						break;
					case "activityPage":
						_activityPageActive = "class=\"active\"";
						break;
					case "programsPage":
						_programsPageActive = "class=\"active\"";
						break;
					case "peoplePage":
						_peoplePageActive = "class=\"active\"";
						break;
					case "websitePage":
						_websitePageActive = "class=\"active\"";
						break;
					case "ticketPage":
						_ticketPageActive = "class=\"active\"";
						break;
					case "settingsPage":
						_settingsPageActive = "class=\"active\"";
						break;
					case "supportPage":
						_supportPageActive = "class=\"active\"";
						break;
					default:
						break;
				}
			}
		}
	}

	private void WaiverCheck(string PageName, Guid userId)
	{
		if ((PageName != "Your Signature is Required"
			&& PageName != "Create a Team Waiver"
			&& PageName != "signWaiver"
			&& PageName != "teamManagement"
			&& PageName != "settingsPage"
			&& PageName != "addEditWaiverPage"))
		{
			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
			// Check if the organization has an active waiver
			var activeWaiver = (from w in dc.Waivers
								where w.OrganizationId == new Guid(organizationId) && w.IsActive == true
								orderby w.CreatedOn descending
								select w).FirstOrDefault();

			if (activeWaiver != null)
			{
				// Check if the user is a member of the team
				var isTeamMember = dc.UserOrganizations.Any(uo => uo.UserId == userId &&
																  uo.OrganizationId == new Guid(organizationId) &&
																  (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending));

				if (isTeamMember)
				{
					// Check if the user has signed the waiver
					var hasSignedWaiver = dc.WaiverUsers.Any(wu => wu.UserId == userId && wu.WaiverId == activeWaiver.WaiverId);

					if (!hasSignedWaiver)
					{
						// Redirect to the Sign Waiver page
						Response.Redirect("/V1/SignWaiver.aspx?organizationId=" + organizationId);
					}
				}
			}
		}
	}
	private void CheckPartnershipStatus(string _requestingOrganizationId, string _acceptingOrganizationId)
	{
		Guid requestingOrganizationId = new Guid(_requestingOrganizationId);
		Guid acceptingOrganizationId = new Guid(_acceptingOrganizationId);
		Guid pendingStatusId = new Guid("1d330c37-ca5c-48a0-b04d-9fc4d4333c44");
		Guid confirmedStatusId = new Guid("3C3E056B-F90E-4EA7-B338-353FBC5EC499");

		using (var db = new CrowdReliefDBDataContext())
		{
			var partnership = db.OrganizationOrganizations
				.FirstOrDefault(o => o.RequestingOrganizationId == requestingOrganizationId &&
									 o.AcceptingOrganizationId == acceptingOrganizationId &&
									 (o.OrganizationOrganizationStatusId == pendingStatusId ||
									  o.OrganizationOrganizationStatusId == confirmedStatusId));
			
			//There is a partnership status of some kind.
			if (partnership != null)
			{
				if (partnership.OrganizationOrganizationStatusId == pendingStatusId)
				{
					//Pending status
					// Hide the divPartners and show a pending request message
					divPartners.Visible = true;
					hypPartner.Visible = false;
					hypRemoveConnection.Visible = true;
					litPartnerMessage.Visible = true;
					litPartnerMessage.Text = "A partnership request is pending.";
				}
				else if (partnership.OrganizationOrganizationStatusId == confirmedStatusId)
				{
					//Pending status
					// Hide the divPartners and show a pending request message
					divPartners.Visible = true;
					hypPartner.Visible = false;
					hypRemoveConnection.Visible = true;
					litPartnerMessage.Visible = true;
					litPartnerMessage.Text = "Your Teams are Connected.";
				}
			}
		}
	}
	protected void btnChangePageStatus_Click(object sender, EventArgs e)
    {
        CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

        bool updateActiveStatus = true;

        var organization = (from o in dc.Organizations
                            where o.OrganizationId == new Guid(organizationId)
                            select o).SingleOrDefault();

        //if (organization != null)
        //{

        //    btnDeactivatePage.Text = "<i class='fa fa-ban text-danger'></i> De-activate This Team";

        //    if (organization.IsActive == true)
        //    {
        //        updateActiveStatus = false;

        //        btnDeactivatePage.Text = "<i class='fa fa-ban text-danger'></i> Re-activate This Team";
        //    }

        //    organization.IsActive = updateActiveStatus;
        //    dc.SubmitChanges();
        //}
    }
    public string TeamName
    {
        get { return _teamName; }
        set { _teamName = value; }
    }
    public string PageName
    {
        get { return _pageName; }
        set { _pageName = value; }
    }
    public string OrganizationId
    {
        get { return organizationId; }
        set { organizationId = value; }
    }
}