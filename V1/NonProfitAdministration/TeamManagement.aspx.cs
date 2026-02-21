using CrowdRelief;
using Stripe;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_NonProfit_TeamRoles : BaseWebForm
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
    public string jsonEvents = string.Empty;
    public string availableDates = string.Empty;
    public string teamCounts = string.Empty;
    public string programId = string.Empty;
	public string teamName = string.Empty;
	public string senderEmail = string.Empty;
	public string senderName = string.Empty;
	public string teamSize = string.Empty;

	protected void Page_Load(object sender, EventArgs e)
    {
        ucTeamFooter.PageName = "teamManagement";
        ucTeamHeader.PageName = "teamManagement";

        #region HEADER PROPERTIES
        ////////////////////////
        //BEGIN HEADER PROPERTIES
        ////////////////////////

        organizationId = Request.QueryString["organizationId"];
        programId = Request.QueryString["programId"];

        string causePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["causePhotoFolder"].ToString();
        _coverImage = causePhotoFolder + "businesscoverimage.png";

        CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
        var organization = (from o in dc.Organizations
                            where o.OrganizationId == new Guid(organizationId)
                            select new { o.Name, o.LogoSquare, o.Description, o.DonationURL, o.Logo, o.CoverImage, o.URLFriendlyName,o.IsActive}).SingleOrDefault();

		txtJoinLink.Text = "https://www.stability.org/join/" + organization.URLFriendlyName;
		txtHelpLink.Text = "https://www.stability.org/GetHelp/" + organization.URLFriendlyName;
		txtVolunteerOpeningsLink.Text = "https://www.stability.org/Openings/" + organization.URLFriendlyName;

		if (organization.IsActive==true)
        {
            btnDeactivatePage.Text = "De-activate This Team ";
        }
        else
        {
            btnDeactivatePage.Text = "Re-activate This Team  ";

        }
        string squareLogo = "/V1/Images/Logo-Placeholder.png";
        if (organization != null)
        {
            hypDonationDashboards.Visible = true;
            hypSettingss.Visible = true;
            hypUpdateTeamInfos.Visible = true;
            btnDeactivatePages.Visible = true;
            hiddenRequest.Visible = true;
			divWaivers.Visible = true;
			divLocationsMapping.Visible = true;
			divTimesheets.Visible = true;

			ucTeamHeader.CoverImage = _coverImage;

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

			if (!string.IsNullOrEmpty(organization.CoverImage))
			{
				//Let's the user change the cover image.
				_coverImage = causePhotoFolder + organization.CoverImage;
			}

        }

		ucTeamHeader.CoverImage = _coverImage;
		ucTeamHeader._teamTitle = organization.Name;
        ucTeamHeader.TeamDescription = organization.Description;
        ucTeamFooter.OrganizationId = organizationId;
        ucTeamHeader.OrganizationId = organizationId;
        ucTeamHeader.TeamLogo = squareLogo;
        Master.FbImageType = "image/jpg";
        Master.FbURL = Request.Url.AbsoluteUri;

        bool isOwner = false;
        #endregion
        hypInviteTeam.NavigateUrl = "/V1/NonProfitAdministration/InviteTeam.aspx?organizationId=" + organizationId;
        hypInviteTeam.Attributes["data-toggle"] = "tooltip";
        hypInviteTeam.Attributes["title"] = "Go To InviteTeam";

        hypDonationDashboard.NavigateUrl = "/V1/NonProfitAdministration/DonationDashboard.aspx?organizationId=" + organizationId;
        hypDonationDashboard.Attributes["data-toggle"] = "tooltip";
        hypDonationDashboard.Attributes["title"] = "Go To DonationDashboard";

        hypInvitedMembers.NavigateUrl = "/V1/NonProfitAdministration/InvitedMembers.aspx?organizationId=" + organizationId;
        hypInvitedMembers.Attributes["data-toggle"] = "tooltip";
        hypInvitedMembers.Attributes["title"] = "Go To InvitedMembers";

        hypRequest.NavigateUrl = "/V1/NonProfitAdministration/ReceivedRequests.aspx?organizationId=" + organizationId;
        hypRequest.Attributes["data-toggle"] = "tooltip";
        hypRequest.Attributes["title"] = "View this team's Request";


        hypSquareLogoUpload.NavigateUrl = "/V1/NonProfitAdministration/SquareLogoUpload.aspx?organizationId=" + organizationId;
        hypSquareLogoUpload.Attributes["data-toggle"] = "tooltip";
        hypSquareLogoUpload.Attributes["title"] = "Go To SquareLogoUpload";

        hypLogoUpload.NavigateUrl = "/V1/NonProfitAdministration/LogoUpload.aspx?organizationId=" + organizationId;
        hypLogoUpload.Attributes["data-toggle"] = "tooltip";
        hypLogoUpload.Attributes["title"] = "Go To LogoUpload";

        hypCoverImageUpload.NavigateUrl = "/V1/NonProfitAdministration/CoverImage1600x600.aspx?organizationId=" + organizationId;
        hypCoverImageUpload.Attributes["data-toggle"] = "tooltip";
        hypCoverImageUpload.Attributes["title"] = "Go To CoverImage1600x600";

        hypManagePhotos.NavigateUrl = "/V1/NonProfitAdministration/ManagePhotos.aspx?organizationId=" + organizationId;
        hypManagePhotos.Attributes["data-toggle"] = "tooltip";
        hypManagePhotos.Attributes["title"] = "Go To ManagePhotos";

        hypMail.NavigateUrl = "/V1/NonProfit/People.aspx?organizationId=" + organizationId + "&type=email";
        hypMail.Attributes["data-toggle"] = "tooltip";
        hypMail.Attributes["title"] = "Go To People (Email)";

        hypSms.NavigateUrl = "/V1/NonProfit/People.aspx?organizationId=" + organizationId + "&type=sms";
        hypSms.Attributes["data-toggle"] = "tooltip";
        hypSms.Attributes["title"] = "Go To People (SMS)";

        hypTickets.NavigateUrl = "/V1/NonProfitAdministration/ListTickets.aspx?organizationId=" + organizationId;
        hypTickets.Attributes["data-toggle"] = "tooltip";
        hypTickets.Attributes["title"] = "Go To Tickets";

        hypReports.NavigateUrl = "/V1/NonProfitAdministration/Reports.aspx?organizationId=" + organizationId;
        hypReports.Attributes["data-toggle"] = "tooltip";
        hypReports.Attributes["title"] = "Go To Reports";

        hypSettings.NavigateUrl = "/V1/NonProfitAdministration/Settings.aspx?organizationId=" + organizationId;
        hypSettings.Attributes["data-toggle"] = "tooltip";
        hypSettings.Attributes["title"] = "Go To Settings";

        hypUpdateTeamInfo.NavigateUrl = "/V1/NonProfit/NonProfitNew.aspx?userActionModal=false&organizationId=" + organizationId;
        hypUpdateTeamInfo.Attributes["data-toggle"] = "tooltip";
        hypUpdateTeamInfo.Attributes["title"] = "Go To NonProfitNew";

		hypNewTeamMember.NavigateUrl = "/V1/NonProfitAdministration/BriefTodaysVolunteer.aspx?organizationId=" + organizationId;

		hypTeamWaiver.NavigateUrl = "/V1/NonProfitAdministration/AddEditWaiver.aspx?userActionModal=false&organizationId=" + organizationId;
		hypTeamWaiver.Attributes["data-toggle"] = "tooltip";
		hypTeamWaiver.Attributes["title"] = "Manage Team Waivers";

		hypCounties.NavigateUrl = "/V1/NonProfitAdministration/LocationsMapping.aspx?userActionModal=false&organizationId=" + organizationId;
		hypCounties.Attributes["data-toggle"] = "tooltip";
		hypCounties.Attributes["title"] = "Location Mapping";

		hypTimesheets.NavigateUrl = "/V1/NonProfitAdministration/TimeSheets.aspx?userActionModal=false&organizationId=" + organizationId;
		hypTimesheets.Attributes["data-toggle"] = "tooltip";
		hypTimesheets.Attributes["title"] = "Timesheet Updates";

		hypHomepageVideos.NavigateUrl = "/V1/NonProfitAdministration/WebsiteVideos.aspx?userActionModal=false&organizationId=" + organizationId;
		hypHomepageVideos.Attributes["data-toggle"] = "tooltip";
		hypHomepageVideos.Attributes["title"] = "Manage Website Videos";

		var teamInformation = (from o in dc.Organizations
							   join u in dc.aspnet_Memberships on o.OwnerId equals u.UserId
							   join p in dc.Profiles on u.UserId equals p.UserId
							   where o.OrganizationId == new Guid(organizationId)
							   select new { TeamName = o.Name, SenderEmail = u.Email, SenderName = p.Firstname + " " + p.Lastname }).Take(1).SingleOrDefault();


		var teamMemberList = (from u in dc.aspnet_Memberships
							 join uo in dc.UserOrganizations on u.UserId equals uo.UserId
							 join p in dc.Profiles on u.UserId equals p.UserId
							 where uo.OrganizationId == new Guid(organizationId)
							 orderby uo.IsOwner
							 && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
							 select uo).Count();

		teamSize = teamMemberList.ToString();
		teamName = teamInformation.TeamName;
		senderEmail = teamInformation.SenderEmail;
		senderName = teamInformation.SenderName;
	}

	[WebMethod]
	public static string SendEmail(string organizationId, string userMessage)
	{
		var errorMessages = new List<string>(); // Collect errors

		try
		{
			using (var dc = new CrowdReliefDBDataContext())
			{
				var teamMemberList = from u in dc.aspnet_Memberships
									 join uo in dc.UserOrganizations on u.UserId equals uo.UserId
									 join p in dc.Profiles on u.UserId equals p.UserId
									 where uo.OrganizationId == new Guid(organizationId)
									 orderby uo.IsOwner
									 && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
									 select new { Fullname = p.Firstname + " " + p.Lastname, u.Email };

				var teamInformation = (from o in dc.Organizations
									   join u in dc.aspnet_Memberships on o.OwnerId equals u.UserId
									   join p in dc.Profiles on u.UserId equals p.UserId
									   where o.OrganizationId == new Guid(organizationId)
									   select new { TeamName = o.Name, o.URLFriendlyName, SenderEmail = u.Email, SenderName = p.Firstname + " " + p.Lastname })
									   .Take(1)
									   .SingleOrDefault();

				if (teamInformation == null)
				{
					throw new Exception("Team information could not be retrieved.");
				}

				string teamName = teamInformation.TeamName;
				string senderEmail = teamInformation.SenderEmail;
				string senderName = teamInformation.SenderName;
				string URLFriendlyName = teamInformation.URLFriendlyName;

				if (teamMemberList.Any())
				{
					foreach (var teamMember in teamMemberList)
					{
						try
						{
							var ldEmailBodyReplacements = new ListDictionary
							{
								{ "<% RecipientsName %>", teamMember.Fullname },
								{ "<% Message %>", userMessage },
								{ "<% Email %>", teamMember.Email },
								{ "<% TeamName %>", teamName },
								{ "<% SenderName %>", senderName },
								{ "<% URLFriendlyName %>", URLFriendlyName }
							};

							//UNCOMMENT FOR TESTING
							//if(teamMember.Email.Contains("robertkgaudet") || teamMember.Fullname.Contains("gaudet"))
							//{ 
								string error = string.Empty;
								Tools.SendEmail(
									userMessage,
									"New Message from " + teamName + " at Stability",
									ldEmailBodyReplacements,
									teamMember.Email,
									teamMember.Fullname,
									"Stability.org",
									"support@stability.org",
									"~\\EmailTemplates\\TeamMemberMessage.html",
									out error
								);
								if (!string.IsNullOrEmpty(error))
								{
									errorMessages.Add(string.Format("Error sending email to {0}: {1}", teamMember.Email, error));
								}
							//}
						}
						catch (Exception ex)
						{
							errorMessages.Add(string.Format("Exception sending email to {0}: {1}", teamMember.Email, ex.Message));
						}
					}
				}
				else
				{
					errorMessages.Add("No team members found to send emails.");
				}
			}
		}
		catch (Exception ex)
		{
			errorMessages.Add(string.Format("General error: {0}", ex.Message));
		}

		// Return summary message
		return errorMessages.Any()
			? string.Format("Emails sent with some errors: {0}", string.Join("; ", errorMessages))
			: "Emails sent successfully!";
	}

	protected void btnChangePageStatus_Click(object sender, EventArgs e)
    {
        organizationId = Request.QueryString["organizationId"];
     
        CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

        bool updateActiveStatus = true;

        var organization = (from o in dc.Organizations
                            where o.OrganizationId == new Guid(organizationId)
                            select o).SingleOrDefault();

        if (organization != null)
        {

               btnDeactivatePage.Text = "De-activate This Team  ";

            if (organization.IsActive == true)
            {
                updateActiveStatus = false;
                btnDeactivatePage.Text = " Re-activate This Team ";

            }
           
            organization.IsActive = updateActiveStatus;
            dc.SubmitChanges();
        }
        Response.Redirect(Request.RawUrl);
    }
   
   
}