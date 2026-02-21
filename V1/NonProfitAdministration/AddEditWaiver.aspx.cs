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

public partial class V1_NonProfit_AddEditWaiver : BaseWebForm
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
		ucTeamHeader.PageName = "Create a Team Waiver";
		ucTeamFooter.PageName = "addEditWaiverPage";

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
			LoadSignedUsers(); // Load the list of users who signed the waiver
		}
	}
	private void LoadWaiver()
	{
		// Ensure organizationId is valid
		if (string.IsNullOrEmpty(organizationId))
		{
			throw new ArgumentException("OrganizationId is required.");
		}

		// Use LINQ to SQL to fetch the latest waiver for the organization
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var waiver = (from w in dc.Waivers
					  where w.OrganizationId == new Guid(organizationId)
					  orderby w.CreatedOn descending
					  select w).FirstOrDefault();

		if (waiver != null)
		{
			txtWaiverTitle.Text = waiver.Title; // Load waiver title
			txtWaiverBody.InnerText = HttpUtility.HtmlDecode(waiver.Body); // Load waiver body
			chkIsActive.Checked = waiver.IsActive ? true : false; // Handle nullable boolean
		}
	}

	protected void btnSubmit_Click(object sender, EventArgs e)
	{
		// Ensure organizationId is valid
		if (string.IsNullOrEmpty(organizationId))
		{
			throw new ArgumentException("OrganizationId is required.");
		}

		string waiverBody = txtWaiverBody.InnerText;
		string title = txtWaiverTitle.Text;
		bool isActive = chkIsActive.Checked;
		string createdBy = Membership.GetUser().UserName; // Get the current user's username

		// Use LINQ to SQL for insert or update
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

		// Check if a waiver already exists for the organization
		var existingWaiver = (from w in dc.Waivers
							  where w.OrganizationId == new Guid(organizationId)
							  select w).FirstOrDefault();

		if (existingWaiver != null)
		{
			// Update the existing waiver
			existingWaiver.Body = waiverBody;
			existingWaiver.Title = title;
			existingWaiver.IsActive = isActive;
			existingWaiver.CreatedBy = userId;
			existingWaiver.CreatedOn = DateTime.Now; // Update the timestamp
		}
		else
		{
			// Insert a new waiver
			Waiver newWaiver = new Waiver
			{
				WaiverId = Guid.NewGuid(), // Generate a new ID
				Body = waiverBody,
				IsActive = isActive,
				Title = title,
				CreatedBy = userId,
				CreatedOn = DateTime.Now,
				OrganizationId = new Guid(organizationId)
			};

			dc.Waivers.InsertOnSubmit(newWaiver);
		}

		// Submit changes to the database
		dc.SubmitChanges();

		// Show success message
		divUpdateMessage.Visible = true;
	}
	private void LoadSignedUsers()
	{
		// Ensure organizationId is valid
		if (string.IsNullOrEmpty(organizationId))
		{
			throw new ArgumentException("OrganizationId is required.");
		}

		// Use LINQ to SQL to fetch users who signed the waiver
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var signedUsers = (from wu in dc.WaiverUsers
						   join p in dc.Profiles on wu.UserId equals p.UserId
						   where wu.WaiverId == (from w in dc.Waivers
												 where w.OrganizationId == new Guid(organizationId)
												 orderby w.CreatedOn descending
												 select w.WaiverId).FirstOrDefault()
						   group new { wu, p } by wu.UserId into g
						   let mostRecent = g.OrderByDescending(x => x.wu.CreatedOn).FirstOrDefault()
						   orderby mostRecent.wu.CreatedOn descending
						   select new
						   {
							   mostRecent.p.UserId, // Include UserId for the profile link
							   mostRecent.p.Firstname,
							   mostRecent.p.Lastname,
							   mostRecent.p.PhoneNumber,
							   mostRecent.p.City,
							   mostRecent.p.State,
							   mostRecent.p.Zip,
							   mostRecent.wu.CreatedOn // Include the date the waiver was signed
						   }).ToList();

		// Bind the data to the GridView
		gvSignedUsers.DataSource = signedUsers;
		gvSignedUsers.DataBind();
	}
}