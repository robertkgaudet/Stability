using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_SignWaiver : BaseWebForm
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
		ucTeamHeader.PageName = "Your Signature is Required";
		ucTeamFooter.PageName = "signWaiver";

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

		if (!IsPostBack)
		{
			LoadWaiver();
		}
	}

	private void LoadWaiver()
	{
		// Ensure organizationId is valid
		if (string.IsNullOrEmpty(Request.QueryString["organizationId"]))
		{
			throw new ArgumentException("OrganizationId is required.");
		}

		string organizationId = Request.QueryString["organizationId"];

		// Use LINQ to SQL to fetch the latest waiver for the organization
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var waiver = (from w in dc.Waivers
					  where w.OrganizationId == new Guid(organizationId)
					  orderby w.CreatedOn descending
					  select w).FirstOrDefault();

		if (waiver != null)
		{
			litWaiverTitle.Text = waiver.Title; // Set the waiver title
			waiverDiv.InnerHtml = HttpUtility.HtmlDecode(waiver.Body); // Load waiver body into the scrollable div
		}
	}

	protected void btnSignWaiver_Click(object sender, EventArgs e)
	{
		// Ensure organizationId is valid
		if (string.IsNullOrEmpty(organizationId))
		{
			throw new ArgumentException("OrganizationId is required.");
		}

		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

		// Insert a record into WaiverUser table
		WaiverUser waiverUser = new WaiverUser
		{
			WaiverUserId = Guid.NewGuid(),
			WaiverId = (from w in dc.Waivers
						where w.OrganizationId == new Guid(organizationId)
						orderby w.CreatedOn descending
						select w.WaiverId).FirstOrDefault(),
			UserId = userId,
			CreatedOn = DateTime.Now
		};

		dc.WaiverUsers.InsertOnSubmit(waiverUser);
		dc.SubmitChanges();

		// Fetch the URLFriendlyName for the organization
		var organization = (from o in dc.Organizations
							where o.OrganizationId == new Guid(organizationId)
							select o.URLFriendlyName).FirstOrDefault();

		if (!string.IsNullOrEmpty(organization))
		{
			// Redirect to the team page using the URLFriendlyName
			Response.Redirect("/Team/" + organization);
		}
		else
		{
			// Handle the case where URLFriendlyName is not set
			throw new Exception("URLFriendlyName is not set for the organization.");
		}
	}
}