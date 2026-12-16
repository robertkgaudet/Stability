using CrowdRelief;
using Microsoft.SqlServer.Server;
//using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IdentityModel.Metadata;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Twilio.TwiML.Voice;

public partial class V1_UserControls_TeamHeader2 : System.Web.UI.UserControl
{
    public string _coverImage = string.Empty;
    public string _teamLogo = string.Empty;
    public string _teamTitle = string.Empty;
    public string _teamDescription = string.Empty;
    public string _pageName = string.Empty;
    public string _URLFriendlyPageName = string.Empty;
    public string _organizationId = string.Empty;
    public string _teamName = string.Empty;
    public string _streamClass = string.Empty;
	public string createChapterLink = string.Empty;
	public string urlFriendlyName = string.Empty;

	private void CheckForPartnerRequests(string organizationId)
	{
		if (string.IsNullOrEmpty(organizationId))
        return;

		Guid pendingStatusId = new Guid("1d330c37-ca5c-48a0-b04d-9fc4d4333c44");

		using (var db = new CrowdReliefDBDataContext())
		{
			// Fetch pending requests to accept
			var requestsToAcceptRaw = (from oo in db.OrganizationOrganizations
									   join o in db.Organizations on oo.RequestingOrganizationId equals o.OrganizationId
									   where oo.AcceptingOrganizationId ==  new Guid(organizationId) &&
											 oo.OrganizationOrganizationStatusId == pendingStatusId
									   select new
									   {
										   oo.OrganizationOrganizationId,
										   o.Name,
										   o.LogoSquare,
										   o.URLFriendlyName,
										   o.Description
									   }).ToList();

			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

			if(requestsToAcceptRaw.Count > 0)
			{
				divPartnerAlert.Visible = true;
				litPartnerApprovalMessage.Text = "✅ Admin Action needed: You have " + requestsToAcceptRaw.Count + " new partners awaiting approval.";
			}
		}
	}
	
	private void LoadPartnerLogos(string organizationId)
	{
		if (string.IsNullOrEmpty(organizationId))
		{
			return;
		}

		Guid confirmedStatusId = new Guid("3C3E056B-F90E-4EA7-B338-353FBC5EC499");
		Guid orgId;
		if (!Guid.TryParse(organizationId, out orgId))
		{
			return;
		}

		using (var db = new CrowdReliefDBDataContext())
		{

			// Fetch accepted partners where organizationId is the RequestingOrganizationId
			var acceptedAsRequester = (from oo in db.OrganizationOrganizations
									   join o in db.Organizations on oo.AcceptingOrganizationId equals o.OrganizationId
									   where oo.RequestingOrganizationId == new Guid(organizationId) &&
											 oo.OrganizationOrganizationStatusId == confirmedStatusId
											 orderby oo.IsDonatedResourceShare, oo.AcceptedOn
									   select new
									   {
										   o.LogoSquare,
										   o.URLFriendlyName,
										   o.Name
									   }).ToList();

			// Fetch accepted partners where organizationId is the AcceptingOrganizationId
			var acceptedAsAccepter = (from oo in db.OrganizationOrganizations
									  join o in db.Organizations on oo.RequestingOrganizationId equals o.OrganizationId
									  where oo.AcceptingOrganizationId == new Guid(organizationId) &&
											oo.OrganizationOrganizationStatusId == confirmedStatusId
											orderby oo.IsDonatedResourceShare, oo.AcceptedOn
									  select new
									  {
										  o.LogoSquare,
										  o.URLFriendlyName,
										  o.Name
									  }).ToList();

			// Combine both accepted partner queries in memory
			var processedPartnerLogos = acceptedAsRequester.Concat(acceptedAsAccepter)
				.Select(p => new PartnerLogo
				{
					LogoSquare = !string.IsNullOrEmpty(p.LogoSquare)
					? "/site/Images/Logos/" + p.LogoSquare
					: "/V1/Images/Logo-Placeholder.png",
					URLFriendlyName = p.URLFriendlyName,
					Name = p.Name
				}).ToList();

			if(processedPartnerLogos.Count() > 0)
			{
				lblPartners.Visible = true;
			}

			// Bind to the Repeater
			PartnerLogosRepeater.DataSource = processedPartnerLogos;
			PartnerLogosRepeater.DataBind();
		}
	}

	  protected void lbleave_Click(object sender, EventArgs e)
    {
        string organizationId = Request.QueryString["organizationId"];
        urlFriendlyName = Request.QueryString["urlFriendlyName"];
        if (HttpContext.Current.User.Identity.IsAuthenticated)
        {
            Guid userId = (Guid)Membership.GetUser().ProviderUserKey;

            using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
            {
                if (!String.IsNullOrEmpty(urlFriendlyName) && organizationId==null)
                {
                    var organizationIdCheck = (from o in dc.Organizations
                                               where o.URLFriendlyName == urlFriendlyName
                                               select new { o.OrganizationId }).SingleOrDefault();

                    if (organizationIdCheck.OrganizationId != Guid.Empty)
                    {
                        organizationId = organizationIdCheck.OrganizationId.ToString();
                    }
                }
                var userOrg = dc.UserOrganizations.FirstOrDefault(uo => uo.UserId == userId && uo.OrganizationId == new Guid(organizationId));

                var userHistory = dc.UserOrganizationHistories.FirstOrDefault(uh => uh.UserOrganizationId == userOrg.UserOrganizationId);

                if (userOrg != null)
                {
                     int previousStatus = (int)userOrg.Status;
                    
                        if (userHistory != null)
                        {
                            userHistory.PreviousStatus = previousStatus;
                            userHistory.StatusChangedOn = DateTime.Now;
                        }
                    
                    else
                    {
                        UserOrganizationHistory history = new UserOrganizationHistory
                        {
                            UserOrganizationHistoryId = Guid.NewGuid(),
                            UserOrganizationId = userOrg.UserOrganizationId,
                            UserId = userId,
                            PreviousStatus = previousStatus,
                            StatusChangedOn = DateTime.Now,
                            DateToReApply = null
                        };
                    }
                    userOrg.Status = (int)RequestStatus.RemovedByUser;
                    dc.SubmitChanges();

                    }
            }

        }
        Response.Redirect(Request.RawUrl);
    }

	protected void lbprimary_Click(object sender, EventArgs e)
    {
        string organizationId = Request.QueryString["organizationId"];
        urlFriendlyName = Request.QueryString["urlFriendlyName"];

        if (HttpContext.Current.User.Identity.IsAuthenticated)
        {
            Guid userId = (Guid)Membership.GetUser().ProviderUserKey;

            using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
            {
                if (!String.IsNullOrEmpty(urlFriendlyName) && organizationId==null)
                {
                    var organizationIdCheck = (from o in dc.Organizations
                                               where o.URLFriendlyName == urlFriendlyName
                                               select new { o.OrganizationId }).SingleOrDefault();

                    if (organizationIdCheck.OrganizationId != Guid.Empty)
                    {
                        organizationId = organizationIdCheck.OrganizationId.ToString();
                    }
                }
                var currentPrimary = dc.UserOrganizations
                                       .FirstOrDefault(uo => uo.UserId == userId && uo.IsPrimary == true && (uo.Status== (int)RequestStatus.Approved || uo.Status== (int)RequestStatus.Pending));
                if (currentPrimary != null)
                {
                    currentPrimary.IsPrimary = false;
                }

                var newPrimary = dc.UserOrganizations
                                   .FirstOrDefault(uo => uo.UserId == userId && uo.OrganizationId == new Guid(organizationId));
                if (newPrimary != null)
                {
                    newPrimary.IsPrimary = true;
                    dc.SubmitChanges();
                }
            }
        }
        Response.Redirect(Request.RawUrl);
    }

    protected void Page_Load(object sender, EventArgs e)
	{ 
		lbVolunteer.Visible = true;
		if(!IsPostBack)
		{
			imgTeamLogo.ImageUrl = _teamLogo;
			litTitle.Text = _teamTitle;
			litMemberDescription.Text = _teamDescription;
			ucTeamNavigation.PageName = _pageName;
			ucTeamNavigation.TeamName = _teamName;
			ucTeamNavigation.organizationId = _organizationId;
			string profilePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["profilePhotoFolder"].ToString();

			if (!String.IsNullOrEmpty(_organizationId))
			{
				string path = Request.Url.AbsolutePath.ToLower();
				CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
				MembershipUser user = Membership.GetUser();
				Guid currentUserId = Guid.Empty;

				if (user != null && user.ProviderUserKey != null)
				{
					 currentUserId = (Guid)user.ProviderUserKey;

					//---------- PAGE HEADER Buttons
					TeamRoles teamRoles = TeamRoleService.GetTeamRoles(currentUserId, new Guid(_organizationId), HttpContext.Current.User.IsInRole("Administrator"));
					if (teamRoles.IsTeamOwner || teamRoles.IsTeamAdministrator || teamRoles.IsSiteAdministrator)
					{
						lbCreateChapter.Visible = true;
						createChapterLink = "/V1/NonProfit/NonProfitNew.aspx?parentOrganizationId=" + _organizationId;
					}

					UserOrganizationHistory userHistory = null;
					var userOrg = dc.UserOrganizations.FirstOrDefault(uo => uo.UserId == currentUserId && uo.OrganizationId == new Guid(_organizationId));

					if (userOrg != null)
					{
						userHistory = dc.UserOrganizationHistories
										.FirstOrDefault(uh => uh.UserOrganizationId == userOrg.UserOrganizationId);
					}
					int? userStatus = null;
					UserOrganization request = dc.UserOrganizations.FirstOrDefault(rr => rr.UserId == currentUserId && rr.OrganizationId == new Guid(_organizationId));
					if (request != null)
					{
						userStatus = request.Status;
					}
					if (userStatus != null)
					{
						if (userStatus == (int)RequestStatus.Pending)
						{
							btnActiveVolunteer.Text = "Request Pending";
							btnActiveVolunteer.Attributes["data-toggle"] = "tooltip";
							btnActiveVolunteer.Attributes["title"] = "Your request is pending for approval";
							btnActiveVolunteer.Visible = true;
							btnActiveVolunteer.Enabled = false;
							btnActiveVolunteer.Style.Add("background-color", "lightgray");
							btnActiveVolunteer.Style.Add("color", "black");
							lbVolunteer.Visible = false;
						}
						else if (userStatus == (int)RequestStatus.Denied && userHistory.DateToReApply >= DateTime.Now)
						{
							btnActiveVolunteer.Text = "Request Denied";
							btnActiveVolunteer.Attributes["data-toggle"] = "tooltip";
							btnActiveVolunteer.Attributes["title"] = string.Format("Your request was denied. You can reapply after {0:dd MMM yyyy}.", userHistory.DateToReApply);
							btnActiveVolunteer.Visible = true;
							btnActiveVolunteer.Enabled = false;
							btnActiveVolunteer.Style.Add("background-color", "lightgray");
							btnActiveVolunteer.Style.Add("color", "black");
							lbVolunteer.Visible = false;
						}

						else if (userStatus == (int)RequestStatus.Blocked)
						{
							btnActiveVolunteer.Text = "Blocked";
							btnActiveVolunteer.Attributes["data-toggle"] = "tooltip";
							btnActiveVolunteer.Attributes["title"] = "You have been blocked from joining this team. Please contact the administrator for more details.";
							btnActiveVolunteer.Visible = true;
							btnActiveVolunteer.Enabled = false;
							btnActiveVolunteer.Style.Add("background-color", "lightgray");
							btnActiveVolunteer.Style.Add("color", "black");
							lbVolunteer.Visible = false;
						}
						else if(userStatus== (int)RequestStatus.RemovedByUser)
						{
							lbVolunteer.Visible=true;
						}
						else if (userOrg.IsPrimary == true && (userStatus == (int)RequestStatus.Approved || userStatus == (int)RequestStatus.Pending))
						{
							lbleave.Visible = true;
							lbVolunteer.Visible = false;
							lbprimary.Visible = false;
						}
						else if (userStatus == (int)RequestStatus.Approved)
						{
							lbVolunteer.Visible = false;
							lbleave.Visible = true;
							lbprimary.Visible = true;
						}
                
					}
					else if (userOrg != null)
					{
						if (userOrg.IsPrimary == true)
						{
							lbleave.Visible = true;
							lbVolunteer.Visible = false;
							lbprimary.Visible = false;

						}
						else
						{
							lbVolunteer.Visible = false;
							lbleave.Visible = true;
							lbprimary.Visible = true;
						}
					}

					if (teamRoles.IsTeamOwner)
					{
						lbleave.Visible = false;
						lbleave.Text = "Transfer team ownership before leaving it.";
						lbleave.CssClass = "btn btn-secondary  btn-large pull-right m-l-md disabled";
						lbleave.Attributes["data-toggle"] = "tooltip";
						lbleave.Attributes["title"] = "Transfer ownership of this team before leaving it.";
						lbleave.Attributes["data-disabled"] = "true";
					}




















				}

				bool? isPrimary = dc.UserOrganizations
					.Where(uo => uo.UserId == currentUserId
						&& uo.OrganizationId == new Guid(_organizationId)
						&& (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending))
					.Select(uo => uo.IsPrimary)
					.FirstOrDefault();

				if (isPrimary == true)
				{
					isprimaryteam.Visible = true;
				}
				else
				{
					isprimaryteam.Visible = false;
				}

				var teamOwnerUserId = dc.Organizations.Where(o => o.OrganizationId == new Guid(_organizationId)).Select(o => o.OwnerId).FirstOrDefault();

				//HAD TWO DB CALLS FOR THIS DATA... NOT EFFICIENT.
				//var teamownerfullname = dc.Profiles.Where(p => p.UserId == teamowner).Select(p => p.Firstname + " " + p.Lastname).FirstOrDefault();
				//var teamownerAddress = dc.Profiles.Where(p => p.UserId == teamowner).Select(p => p.City + ", " + p.State).FirstOrDefault();

				//DO IT THIS WAY INSTEAD SO YOU ONLY HAVE ONE CALL
				var teamOwner = (from p in dc.Profiles
									where p.UserId == teamOwnerUserId
									select new { fullname = p.Firstname + "  " + p.Lastname, p.Title, ownerCityState = p.City + ", " + p.State }).SingleOrDefault();

				string icon = "";
				bool isStabilityVerified = dc.Profiles .Any(p => p.UserId == teamOwnerUserId && p.IsDisasterReadyCertified);

				if (isStabilityVerified == true)
				{
					icon = "<a href='/V1/Member/Default.aspx?userId=" + teamOwnerUserId + "'>" +
								"<img src='/site/Images/Logos/purplebadge.png' style='width: 20px; height: 20px; margin-left:-2px; ' data-toggle='tooltip' title='Stability Verified'/>" +
							"</a>";
				}

				string teamlogo = "";
				string teamlogo1 = "";
				string teamlogo2 = "";

				var isPrimaryOrganization = (from o in dc.Organizations
										join uo in dc.UserOrganizations on o.OrganizationId equals uo.OrganizationId
										where uo.UserId == teamOwnerUserId && uo.IsPrimary == true && (uo.Status== (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
										select new
										{
											o.LogoSquare,
											o.OrganizationId,
											o.Name,
											uo.ShowTeamLogo,
										}).FirstOrDefault();

				LoadPartnerLogos(_organizationId);
				if (isPrimaryOrganization != null)
				{
					string primarytitle = isPrimaryOrganization.Name + " Verified";
					teamlogo = "<a href='/V1/NonProfit/Default.aspx?organizationId=" + isPrimaryOrganization.OrganizationId + "'>" +
								"<img src='" +
								(!string.IsNullOrEmpty(isPrimaryOrganization.LogoSquare)
									? "/site/Images/Logos/" + isPrimaryOrganization.LogoSquare
									: "/V1/Images/Logo-Placeholder.png") +
								"' style='width: 20px; height: 20px; margin-left:-2px;' data-toggle='tooltip' title='" + primarytitle + "' />" +
								"</a>";
				}

				Guid orgId;
				if (Guid.TryParse(_organizationId, out orgId))
				{
					var userOrg = dc.UserOrganizations
									.FirstOrDefault(uo => uo.UserId == currentUserId && uo.OrganizationId == orgId && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending));

					if (userOrg != null)
					{
						var orgUser = dc.Organizations
										.Where(o => o.OrganizationId == orgId)
										.Select(o => new
										{
											o.LogoSquare,
											o.OrganizationId,
											o.Name,
											userOrg.ShowTeamLogo
										}).FirstOrDefault();

						if (orgUser != null && orgUser.ShowTeamLogo == true)
						{
							string primarytitle1 = orgUser.Name + " Verified";
							teamlogo1 = "<a href='/V1/NonProfit/Default.aspx?organizationId=" + orgUser.OrganizationId + "'>" +
										"<img src='" +
										(!string.IsNullOrEmpty(orgUser.LogoSquare)
											? "/site/Images/Logos/" + orgUser.LogoSquare
											: "/V1/Images/Logo-Placeholder.png") +
										"' style='width: 20px; height: 20px; margin-left:-2px;' data-toggle='tooltip' title='" + primarytitle1 + "' />" +
										"</a>";
						}
					}
				}
				else
				{
					var orgUserr = (from o in dc.Organizations
									join uo in dc.UserOrganizations on o.OrganizationId equals uo.OrganizationId
									where uo.UserId == currentUserId && uo.ShowTeamLogo == true && (uo.Status== (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
									orderby o.CreatedOn descending
									select new
									{
										o.LogoSquare,
										o.OrganizationId,
										o.Name,
										uo.ShowTeamLogo,
									}).FirstOrDefault();

					if (orgUserr != null && orgUserr.ShowTeamLogo == true)
					{
						string primarytitle2 = orgUserr.Name + " Verified";
						teamlogo2 = "<a href='/V1/NonProfit/Default.aspx?organizationId=" + orgUserr.OrganizationId + "'>" +
									"<img src='" +
									(!string.IsNullOrEmpty(orgUserr.LogoSquare)
										? "/site/Images/Logos/" + orgUserr.LogoSquare
										: "/V1/Images/Logo-Placeholder.png") +
									"' style='width: 20px; height: 20px; margin-left:-2px;' data-toggle='tooltip' title='" + primarytitle2 + "' />" +
									"</a>";
					}
				}

				string finalTeamLogo = !string.IsNullOrEmpty(teamlogo) ? teamlogo : !string.IsNullOrEmpty(teamlogo1) ? teamlogo1 : teamlogo2;

				var profilePhoto = (from p in dc.Photos
									join ph in dc.ProfilePhotos on p.PhotoId equals ph.PhotoId
									where ph.UserId == teamOwnerUserId
									orderby p.CreatedOn descending
									select p).Take(1).SingleOrDefault();
				string virtualPathh;
				if (profilePhoto != null)
				{
					virtualPathh = profilePhotoFolder + profilePhoto.FilenameCropped;
					string physicalPath = Server.MapPath(virtualPathh);

					if (!File.Exists(physicalPath))
					{
						virtualPathh = "~/V1/Images/icons8-customer-64.png";
					}
				}
				else
				{
					virtualPathh = "~/V1/Images/icons8-customer-64.png";
				}
				string statushtml = "";
				if (teamOwnerUserId != currentUserId)
				{
					var UserUser = (from uu in dc.UserUsers
									join uus in dc.UserUserStatus on uu.UserUserStatusId equals uus.UserUserStatusId
									where
									(uu.RequestingUserId == currentUserId &&
									uu.AcceptingUserId == teamOwnerUserId)
									||
									(uu.RequestingUserId == teamOwnerUserId &&
									uu.AcceptingUserId == currentUserId)
									select new { uus.Status }).Take(1).SingleOrDefault();
					if (UserUser != null)
					{
						if (UserUser.Status == "Connected")
						{
							statushtml = "Friends";
						}
						else if (UserUser.Status == "Pending")
						{
							statushtml = "Connection Pending";
						}
						else if (UserUser.Status == "Delete")
						{
							statushtml = "Connection Delete";
						}
						else if (UserUser.Status == "Blocked")
						{
							statushtml = "Connection Blocked";
						}
					}
				}




				string photourl = VirtualPathUtility.ToAbsolute(virtualPathh);
				string connectionHtml = "";
				string cardHtml = "";
				if (teamOwnerUserId != currentUserId && statushtml == "")
				{
					connectionHtml = "<p class='connection'>" +
								"<a href=''id='btnSendRequest' data-userid='" + teamOwnerUserId + "' data-senderid='" + currentUserId + "'>Send Connection Request</a>" +
							"</p>";
				}
				if (!string.IsNullOrEmpty(teamOwnerUserId.ToString() ))
				{
					string title = !string.IsNullOrEmpty(teamOwner.Title) ? "<i>" + teamOwner.Title + "</i><br>" : "";

					if (connectionHtml != "" && statushtml == "")
					{
						cardHtml = "<div class='card'>" +
							"<img src='" + photourl + "' class='avatar' />" +
							"<div class='info'>" +
								"<div class='name-row'>" +
									"<h2><a href='/V1/Member/Default.aspx?userId=" + teamOwnerUserId + "' class='adminCardName'>" + teamOwner.fullname + "</a></h2>" +
									"<span class='badgge'>" + icon + "</span>" +
									"<span class='badgge'>" + finalTeamLogo + "</span>" +
								"</div>" +
									"<p class='location small'>" + title + teamOwner.ownerCityState + "</p>" +
									connectionHtml +
								"<span class='badge badge-info'>Team Owner</span>" +
							"</div>" +
							"</div>";
					}
					else if (statushtml != null && teamOwnerUserId != currentUserId)
					{
						cardHtml = "<div class='card'>" +
								"<img src='" + photourl + "' class='avatar' />" +
								"<div class='info'>" +
									"<div class='name-row'>" +
										"<h2><a href='/V1/Member/Default.aspx?userId=" + teamOwnerUserId	 + "' class='adminCardName'>" + teamOwner.fullname + "</a></h2>" +
										"<span class='badgge'>" + icon + "</span>" +
										"<span class='badgge'>" + finalTeamLogo + "</span>" +
									"</div>" +
									"<p class='location small'>" + title + teamOwner.ownerCityState + "</p>" +
									"<p class='connection'>" +
									"<strong>" + statushtml + "</strong>" +
									"</p>" +
									"<span class='badge badge-info'style='bottom:10px;'>Team Owner</span>" +
								"</div>" +
								"</div>";
					}
					else
					{
						cardHtml = "<div class='card'>" +
								"<img src='" + photourl + "' class='avatar' />" +
								"<div class='info'>" +
									"<div class='name-row'>" +
										"<h2><a href='/V1/Member/Default.aspx?userId=" + teamOwnerUserId + "' class='adminCardName'>" + teamOwner.fullname + "</a></h2>" +
										"<span class='badgge'>" + icon + "</span>" +
										"<span class='badgge'>" + finalTeamLogo + "</span>" +
									"</div>" +
									"<p class='location small'>" + title + teamOwner.ownerCityState + "</p>" +
									"<p class='connection'>" +
									"</p>" +
									"<span class='badge badge-info'style='bottom:10px;'>Team Owner</span>" +
								"</div>" +
								"</div>";
					}
				}
				int teamAdministratorCount = 0;
				if (teamOwnerUserId !=null)
				{
						teamAdministratorCount = 1;
				}
				var teamAdministratoUserId = (from uo in dc.UserOrganizations
													join p in dc.Profiles on uo.UserId equals p.UserId
													join u in dc.aspnet_Memberships on p.UserId equals u.UserId
													where uo.OrganizationId == new Guid(_organizationId)
													&& uo.IsTeamAdministrator == true
													&& (uo.Status== (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
												orderby u.CreateDate ascending
												select uo.UserId).ToList();

				string allTeamAdminCards = "";
				string connectionHtml1 = "";





				foreach (var userId in teamAdministratoUserId)
				{
					string teamlogoo = "";
					string teamlogoo1 = "";
					string teamlogoo2 = "";
					string icons = "";


					//ALSO TRHEE CALLS, MOVED TO ONE CALL BELOW
					//var teamAdministratorfullname = dc.Profiles
					//    .Where(p => p.UserId == userId)
					//    .Select(p => p.Firstname + " " + p.Lastname)
					//    .FirstOrDefault();

					//var teamAdministratorAddress = dc.Profiles
					//    .Where(p => p.UserId == userId)
					//    .Select(p => p.City + ", " + p.State)
					//    .FirstOrDefault();

					var teamAdministrator = (from p in dc.Profiles
												where p.UserId == userId
												select new { teamAdminCityState = p.City + ", " + p.State, p.Title, teamFullName = p.Firstname + " " + p.Lastname }).SingleOrDefault();

					var teamAdministratoprofilePhoto = (from p in dc.Photos
														join ph in dc.ProfilePhotos on p.PhotoId equals ph.PhotoId
														where ph.UserId == userId
														orderby p.CreatedOn descending
														select p).Take(1).SingleOrDefault();

					bool isStabilityVerifiedy = dc.Profiles.Any(p => p.UserId == userId && p.IsDisasterReadyCertified);

					if (isStabilityVerifiedy == true)
					{
						icons = "<a href='/V1/Member/Default.aspx?userId=" + userId + "'>" +
											"<img src='/site/Images/Logos/purplebadge.png' style='width: 20px; height: 20px; margin-left:-2px; ' data-toggle='tooltip' title='Stability Verified'/>" +
										"</a>";
					}

					var isprimaryorgg = (from o in dc.Organizations
											join uo in dc.UserOrganizations on o.OrganizationId equals uo.OrganizationId
											where uo.UserId == userId && uo.IsPrimary == true && (uo.Status== (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
											select new
											{
												o.LogoSquare,
												o.OrganizationId,
												o.Name,
												uo.ShowTeamLogo,
											}).FirstOrDefault();

					if (isprimaryorgg != null)
					{
						string primarytitle = isprimaryorgg.Name + " Verified";
						teamlogoo = "<a href='/V1/NonProfit/Default.aspx?organizationId=" + isprimaryorgg.OrganizationId + "'>" +
									"<img src='" +
									(!string.IsNullOrEmpty(isprimaryorgg.LogoSquare)
										? "/site/Images/Logos/" + isprimaryorgg.LogoSquare
										: "/V1/Images/Logo-Placeholder.png") +
									"' style='width: 20px; height: 20px; margin-left:-2px;' data-toggle='tooltip' title='" + primarytitle + "' />" +
									"</a>";
					}

					Guid orggId;
					if (Guid.TryParse(_organizationId, out orggId))
					{
						var userOrg = dc.UserOrganizations
										.FirstOrDefault(uo => uo.UserId == userId && uo.OrganizationId == orgId && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending));

						if (userOrg != null)
						{
							var orgUser = dc.Organizations
											.Where(o => o.OrganizationId == orgId)
											.Select(o => new
											{
												o.LogoSquare,
												o.OrganizationId,
												o.Name,
												userOrg.ShowTeamLogo
											}).FirstOrDefault();

							if (orgUser != null && orgUser.ShowTeamLogo == true)
							{
								string primarytitle1 = orgUser.Name + " Verified";
								teamlogoo1 = "<a href='/V1/NonProfit/Default.aspx?organizationId=" + orgUser.OrganizationId + "'>" +
											"<img src='" +
											(!string.IsNullOrEmpty(orgUser.LogoSquare)
												? "/site/Images/Logos/" + orgUser.LogoSquare
												: "/V1/Images/Logo-Placeholder.png") +
											"' style='width: 20px; height: 20px; margin-left:-2px;' data-toggle='tooltip' title='" + primarytitle1 + "' />" +
											"</a>";
							}
						}
					}
					else
					{
						var orgUserr = (from o in dc.Organizations
										join uo in dc.UserOrganizations on o.OrganizationId equals uo.OrganizationId
										where uo.UserId == userId && uo.ShowTeamLogo == true && (uo.Status== (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
										orderby o.CreatedOn descending
										select new
										{
											o.LogoSquare,
											o.OrganizationId,
											o.Name,
											uo.ShowTeamLogo,
										}).FirstOrDefault();

						if (orgUserr != null && orgUserr.ShowTeamLogo == true)
						{
							string primarytitle2 = orgUserr.Name + " Verified";
							teamlogoo2 = "<a href='/V1/NonProfit/Default.aspx?organizationId=" + orgUserr.OrganizationId + "'>" +
										"<img src='" +
										(!string.IsNullOrEmpty(orgUserr.LogoSquare)
											? "/site/Images/Logos/" + orgUserr.LogoSquare
											: "/V1/Images/Logo-Placeholder.png") +
										"' style='width: 20px; height: 20px; margin-left:-2px;' data-toggle='tooltip' title='" + primarytitle2 + "' />" +
										"</a>";
						}
					}

					string finalTeamLogoo = !string.IsNullOrEmpty(teamlogoo) ? teamlogoo :
											!string.IsNullOrEmpty(teamlogoo1) ? teamlogoo1 :
											teamlogoo2;

					string virtualPath = "";
					if (teamAdministratoprofilePhoto != null)
					{
						virtualPath = profilePhotoFolder + teamAdministratoprofilePhoto.FilenameCropped;
						string physicalPath = HttpContext.Current.Server.MapPath(virtualPath);

						if (!File.Exists(physicalPath))
						{
							virtualPath = "~/V1/Images/icons8-customer-64.png";
						}
					}
					else
					{
						virtualPath = "~/V1/Images/icons8-customer-64.png";
					}
					string statushtml1 = "";
					if (userId != currentUserId)
					{
						var UserUser = (from uu in dc.UserUsers
										join uus in dc.UserUserStatus on uu.UserUserStatusId equals uus.UserUserStatusId
										where
										(uu.RequestingUserId == currentUserId &&
										uu.AcceptingUserId == userId)
										||
										(uu.RequestingUserId == userId &&
										uu.AcceptingUserId == currentUserId)
										select new { uus.Status }).Take(1).SingleOrDefault();
						if (UserUser != null)
						{
							if (UserUser.Status == "Connected")
							{
								statushtml1 = "Friends";
							}
							else if (UserUser.Status == "Pending")
							{
								statushtml1 = " Connection Pending";
							}
							else if (UserUser.Status == "Delete")
							{
								statushtml1 = "Connection Delete";
							}
							else if (UserUser.Status == "Blocked")
							{
								statushtml1 = "Connection Blocked";
							}
						}
					}
					string photoUrl = VirtualPathUtility.ToAbsolute(virtualPath);
					if (userId != currentUserId && statushtml1 == "")
					{
						connectionHtml1 = "<p class='connection'>" +
									"<a href=''id='btnSendRequest' data-userid='" + userId + "' data-senderid='" + currentUserId + "'>Send Connection Request</a>" +
								"</p>";
					}

					string teamAdminTitle = !string.IsNullOrEmpty(teamAdministrator.Title) ? "<i>" + teamAdministrator.Title + "</i><br>" : "";

					if (connectionHtml1 != "" && statushtml1 == "")
					{
						allTeamAdminCards +=
							"<div class='card'>" +
								"<img src='" + photoUrl + "' class='avatar' />" +
								"<div class='info'>" +
									"<div class='name-row'>" +
										"<h2><a href='/V1/Member/Default.aspx?userId=" + userId + "' class='adminCardName'>" + teamAdministrator.teamFullName + "</a></h2>" +
										"<span class='badgge'>" + icons + "</span>" +
										"<span class='badgge'>" + finalTeamLogoo + "</span>" +
									"</div>" +
									"<p class='location small'>" + teamAdminTitle + teamAdministrator.teamAdminCityState + "</p>" +
									connectionHtml1 +
								"</div>" +
							"</div>";
					}
					else if (statushtml1 != null && userId != currentUserId)
					{
						allTeamAdminCards +=
							"<div class='card'>" +
							"<img src='" + photoUrl + "' class='avatar' />" +
							"<div class='info'>" +
								"<div class='name-row'>" +
									"<h2><a href='/V1/Member/Default.aspx?userId=" + userId + "' class='adminCardName'>" + teamAdministrator.teamFullName + "</a></h2>" +
										"<span class='badgge'>" + icons + "</span>" +
										"<span class='badgge'>" + finalTeamLogoo + "</span>" +
								"</div>" +
									"<p class='location small'>" + teamAdminTitle + teamAdministrator.teamAdminCityState + "</p>" +
										"<p class='connection font-trans'>" + statushtml1 + "</p>" +
							"</div>" +
							"</div>";
					}
					else
					{
						allTeamAdminCards +=
								"<div class='card'>" +
								"<img src='" + photoUrl + "' class='avatar' />" +
								"<div class='info'>" +
									"<div class='name-row'>" +
										"<h2><a href='/V1/Member/Default.aspx?userId=" + userId + "' class='adminCardName'>" + teamAdministrator.teamFullName + "</a></h2>" +
										"<span class='badgge'>" + icons + "</span>" +
											"<span class='badgge'>" + finalTeamLogoo + "</span>" +
									"</div>" +
									"<p class='location small'>" + teamAdminTitle + teamAdministrator.teamAdminCityState + "</p>" +
											"<p class='connection'>" +
								"</p>" +
								"</div>" +
							"</div>";
					}
					teamAdministratorCount++;
				}

				ltTeamAdministrators.Text = "<div class='card-container'>" + cardHtml + allTeamAdminCards + "</div>";
				hfTeamAdminCount.Value = teamAdministratorCount.ToString();
			}
			if (!String.IsNullOrEmpty(_organizationId))
			{
				CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

				var parentOrganization = (from o in dc.Organizations
										  where o.OrganizationId == new Guid(_organizationId)
										  select new { o.Name, o.ParentOrganizationId }).SingleOrDefault();

				if (parentOrganization != null)
				{
					if (parentOrganization.ParentOrganizationId != new Guid(_organizationId))
					{
						var parentOrganizationName = (from o in dc.Organizations
													  where o.OrganizationId == parentOrganization.ParentOrganizationId
													  select new { o.Name }).SingleOrDefault();
						if (parentOrganizationName != null)
						{
							//Don't show if this IS the parent id.
							hypParentOrganization.Visible = true;
							hypParentOrganization.Text = "Chapter of " + parentOrganizationName.Name;
							hypParentOrganization.NavigateUrl = "/V1/NonProfit/Default.aspx?organizationId=" + parentOrganization.ParentOrganizationId;
						}
					}
				}
			}
		}

		CheckForPartnerRequests(_organizationId);
	}
	   protected void AddNotificationsAndSendEmail(object sender, EventArgs e)
    {
        string organizationId = Request.QueryString["organizationId"];
        urlFriendlyName = Request.QueryString["urlFriendlyName"];

        if (HttpContext.Current.User.Identity.IsAuthenticated)
        {
            Guid userId = (Guid)Membership.GetUser().ProviderUserKey;
            using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
            {
                if (!String.IsNullOrEmpty(urlFriendlyName) && organizationId == null)
                {
                    var organizationIdCheck = (from o in dc.Organizations
                                               where o.URLFriendlyName == urlFriendlyName
                                               select new { o.OrganizationId }).SingleOrDefault();

                    if (organizationIdCheck.OrganizationId != Guid.Empty)
                    {
                        organizationId = organizationIdCheck.OrganizationId.ToString();
                    }
                }
                var adminOwners = dc.UserOrganizations
               .Where(uo =>
                uo.OrganizationId == new Guid(organizationId) &&
               (uo.Status== (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending) &&
            (uo.IsTeamAdministrator == true || uo.IsOwner == true)
            )
          .Select(uo => uo.UserId)
          .ToList();

                string orgName = dc.Organizations
                  .Where(o => o.OrganizationId == new Guid(organizationId))
                  .Select(o => o.Name)
                  .FirstOrDefault();
                string userName = dc.Profiles
                  .Where(p => p.UserId == userId)
                  .Select(p => p.Firstname + " " + p.Lastname)
                  .FirstOrDefault();
                string message = "<a href='/V1/Member/Default.aspx?userId=" + userId + "'>" + userName + "</a> has requested to join your team " + orgName + ".";
                foreach (var adminUserId in adminOwners)
                {
                    var userEmail = (from m in dc.aspnet_Memberships
                                     where m.UserId == adminUserId
                                     select m.Email).FirstOrDefault();

                    BaseWebForm.AddNotifications(
                        NotificationType.Like,
                        FeatureTypeEnum.TeamRequest,
                        "Team Join Request",
                         message,
                        adminUserId,
                        true,
                        organizationId,
                        new Guid(organizationId)
                    );

                    ListDictionary ldEmailBodyReplacements = new ListDictionary
                {
                    { "##UserName##", userName },
                    { "##OrganizationName##", orgName },
                    { "##OrganizationId##", organizationId.ToString() },
             
                  };
                    string error = string.Empty;
                    Tools.SendEmail(
                        userEmail,                                    
                        "New Team Join Request",                      
                        ldEmailBodyReplacements,                      
                        userEmail,                     
                        "Stability Team Alert",                        
                        string.Empty,                                  
                        string.Empty,                                 
                        "~/EmailTemplates/TeamJoinRequest.html",       
                        out error
                    );

                }

            }
        }
    }

    protected void lbVolunteer_Click(object sender, EventArgs e)
    {
        string organizationId = Request.QueryString["organizationId"];
        urlFriendlyName = Request.QueryString["urlFriendlyName"];
        if (!HttpContext.Current.User.Identity.IsAuthenticated)
        {
            //string returnUrl = Server.UrlEncode(Request.RawUrl);
            Response.Redirect("~/Join/" + urlFriendlyName);
            return;
        }
        else
        {
            if (!string.IsNullOrEmpty(organizationId) || urlFriendlyName!=null)
            {
                Guid userId = (Guid)Membership.GetUser().ProviderUserKey;
                UserOrganizationHistory userHistory = null;


                using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
                {

                    if (!String.IsNullOrEmpty(urlFriendlyName) && organizationId == null)
                    {
                        var organizationIdCheck = (from o in dc.Organizations
                                                   where o.URLFriendlyName == urlFriendlyName
                                                   select new { o.OrganizationId }).SingleOrDefault();

                        if (organizationIdCheck.OrganizationId != Guid.Empty)
                        {
                            organizationId = organizationIdCheck.OrganizationId.ToString();
                        }
                    }
                    var userOrg = dc.UserOrganizations
                                .FirstOrDefault(uo => uo.UserId == userId && uo.OrganizationId == new Guid(organizationId));
                    int? previousStatus = null;

                    if (userOrg == null)
                    {
						//User is not yet a member, add them.
                        userOrg = new UserOrganization
                        {
                            UserOrganizationId = Guid.NewGuid(),
                            UserId = userId,
                            OrganizationId = new Guid(organizationId),
                            ShowTeamLogo = false,
                            TeamVerifiedDate = DateTime.Now,
                            IsPrimary = false,
                            IsPreviousOwner = false,
                            IsTeamAdministrator = false,
                            IsOwner = false,
                            Status = (int)RequestStatus.Pending
                        };

                        dc.UserOrganizations.InsertOnSubmit(userOrg);
                    }
                    else
                    {
						//Put them back into pending mode.
                        previousStatus = userOrg.Status;
                        userOrg.Status = (int)RequestStatus.Pending;
                        userHistory = dc.UserOrganizationHistories
                                  .FirstOrDefault(uh => uh.UserOrganizationId == userOrg.UserOrganizationId);
                    }

                    if (userHistory == null)
                    {
                        UserOrganizationHistory history = new UserOrganizationHistory
                        {
                            UserOrganizationHistoryId = Guid.NewGuid(),
                            UserOrganizationId = userOrg.UserOrganizationId,
                            UserId = userId,
                            PreviousStatus = (int)RequestStatus.Pending,
                            StatusChangedOn = DateTime.Now,
                            DateToReApply = null
                        };

                        dc.UserOrganizationHistories.InsertOnSubmit(history);
                    }
                    else
                    {
                        userHistory.PreviousStatus = previousStatus ?? 0;
                        userHistory.StatusChangedOn = DateTime.Now;

                    }
                    dc.SubmitChanges();

                    AddNotificationsAndSendEmail(null, EventArgs.Empty);
                }
            }
        }
        Response.Redirect(Request.RawUrl);
    }

	public class PartnerLogo
	{
		public string LogoSquare { get; set; }
		public string URLFriendlyName { get; set; }
		public string Name { get; set; }
	}
	public string StreamClass
    {
        get { return _streamClass; }
        set { _streamClass = value; }
    }
    public string OrganizationId
    {
        get { return _organizationId; }
        set { _organizationId = value; }
    }
    public string URLFriendlyPageName
    {
        get { return _URLFriendlyPageName; }
        set { _URLFriendlyPageName = value; }
    }
    public string PageName
    {
        get { return _pageName; }
        set { _pageName = value; }
    }
    public string TeamName
    {
        get { return _teamName; }
        set { _teamName = value; }
    }

    public string TeamLogo
    {
        get { return _teamLogo; }
        set { _teamLogo = value; }
    }
    public string CoverImage
    {
        get { return _coverImage; }
        set { _coverImage = value; }
    }
    public string TeamTitle
    {
        get { return _teamTitle; }
        set { _teamTitle = value; }
    }
    public string TeamDescription
    {
        get { return _teamDescription; }
        set { _teamDescription = value; }
    }
}