using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_NonProfit_Settings : BaseWebForm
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
    protected void Page_Load(object sender, EventArgs e)
	{
		ucTeamFooter.PageName = "settingsPage";
		ucTeamHeader.PageName = "Settings";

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
							select new { o.Name, o.ProxyWebsiteURL, o.LogoSquare, o.IsWebsiteActive, o.RespondToTickets, o.HideTeamList, o.Description, o.Logo, o.CoverImage, o.URLFriendlyName,o.EnableTeamMemberVerification }).SingleOrDefault();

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
			if(User.IsInRole("Administrator"))
			{
				divWebsite.Visible = true;
			}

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

		if (!IsPostBack)
		{
			bool isWebsiteActive = organization.IsWebsiteActive != null ? (bool)organization.IsWebsiteActive : false;
			string proxyWebsiteURL = organization.ProxyWebsiteURL;
			bool respondToTickets = organization.RespondToTickets != null ? (bool)organization.RespondToTickets : false;
			bool hideTeamList = organization.HideTeamList != null ? (bool)organization.HideTeamList : false;
			bool teamMemberVerification = organization.EnableTeamMemberVerification != null ? (bool)organization.EnableTeamMemberVerification : false;
			chkEnableTicketing.Checked = respondToTickets;
			chkHideTeamList.Checked = hideTeamList;
			chkEnableTeamVerification.Checked = teamMemberVerification;
			if (User.IsInRole("Administrator"))
			{
				chkWebsite.Checked = isWebsiteActive;
				txtProxyWebsiteURL.Value = proxyWebsiteURL;
			}
		}
		else
		{
			divUpdateMessage.Visible = true;
		}
	}
	protected void btnSubmit_Click(object sender, EventArgs e)
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var organization = (from o in dc.Organizations
							where o.OrganizationId == new Guid(organizationId)
							select o).SingleOrDefault();

		if (User.IsInRole("Administrator"))
		{
			organization.IsWebsiteActive = chkWebsite.Checked;
			organization.ProxyWebsiteURL = txtProxyWebsiteURL.Value;
		}
		organization.RespondToTickets = chkEnableTicketing.Checked;
		organization.HideTeamList = chkHideTeamList.Checked;
		organization.EnableTeamMemberVerification = chkEnableTeamVerification.Checked;
        dc.SubmitChanges();
		divUpdateMessage.Visible = true;
	}
    protected void btnPaymentConfig_Click(object sender, EventArgs e)
    {
        string organizationId = Request.QueryString["organizationId"];

        if (!string.IsNullOrEmpty(organizationId))
        {
            Response.Redirect("~/V1/NonProfit/AddEditTransactionConfigSetting.aspx?organizationId=" + organizationId);
        }
        else
        {
            Response.Redirect("~/V1/NonProfit/AddEditTransactionConfigSetting.aspx");
        }
    }
}