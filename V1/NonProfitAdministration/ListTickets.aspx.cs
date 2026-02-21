using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_ListTickets : BaseWebForm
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
	protected void Page_Load(object sender, EventArgs e)
	{
		ucTeamFooter.PageName = "ticketListPage";
		ucTeamHeader.PageName = "Ticket List";

		LoadTickets();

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
							select new { o.Name, o.LogoSquare, o.Description, o.Logo, o.CoverImage, o.URLFriendlyName }).SingleOrDefault();

		string squareLogo = "/V1/Images/Logo-Placeholder.png";
		if (organization != null)
		{
			if (!string.IsNullOrEmpty(organization.CoverImage))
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
	}

	private void LoadTickets()
	{
		// Get filter parameters from query string
		string organizationIdString = Request.QueryString["organizationid"];
		string eventIdString = Request.QueryString["eventid"];
		string vulnerabilitiesString = Request.QueryString["vulnerabilities"];
		string housingSituationString = Request.QueryString["housingsituation"];
		string recoveryStateString = Request.QueryString["recoverystate"];
		string basicNeedsString = Request.QueryString["basicneeds"];

		Guid? organizationId = !string.IsNullOrEmpty(organizationIdString) ? new Guid(organizationIdString) : (Guid?)null;
		Guid? eventId = !string.IsNullOrEmpty(eventIdString) ? new Guid(eventIdString) : (Guid?)null;
		Guid? recoveryState = !string.IsNullOrEmpty(recoveryStateString) ? new Guid(recoveryStateString) : (Guid?)null;

		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
		{
			var tickets = (from h in dc.Helps
						   join oh in dc.OrganizationHelps on h.HelpId equals oh.HelpId into orgGroup
						   from org in orgGroup.DefaultIfEmpty()
						   join uq in dc.UserQualifiers on h.HelpId equals uq.HelpId into vulnGroup
						   from vuln in vulnGroup.DefaultIfEmpty()
						   join uh in dc.UserHousings on h.HelpId equals uh.HelpId into housingGroup
						   from housing in housingGroup.DefaultIfEmpty()
						   join us in dc.UserSliderTicks on h.HelpId equals us.HelpId into recoveryGroup
						   from recovery in recoveryGroup.DefaultIfEmpty()
						   join ubn in dc.UserBasicNeeds on h.HelpId equals ubn.HelpId into basicNeedsGroup
						   from basicNeeds in basicNeedsGroup.DefaultIfEmpty()
						   join p in dc.Profiles on h.UserId equals p.UserId into profileGroup
						   from profile in profileGroup.DefaultIfEmpty()
						   join pa in dc.ProfileAddresses on profile.ProfileId equals pa.ProfileId into profileAddressGroup
						   from profileAddress in profileAddressGroup.DefaultIfEmpty()
						   join a in dc.Addresses on profileAddress.AddressId equals a.AddressId into addressGroup
						   from address in addressGroup.DefaultIfEmpty()
						   where (!organizationId.HasValue || org.OrganizationId == organizationId)
							  && (!eventId.HasValue || h.EventId == eventId)
							  && (string.IsNullOrEmpty(vulnerabilitiesString) || vuln.RebuildStatus.Status.Contains(vulnerabilitiesString))
							  && (string.IsNullOrEmpty(housingSituationString) || housing.Housing.Housing1.Contains(housingSituationString))
							  && (!recoveryState.HasValue || recovery.SliderTickId == recoveryState)
							  && (string.IsNullOrEmpty(basicNeedsString) || basicNeeds.RebuildStatus.Status.Contains(basicNeedsString))
						   group new
						   {
							   h.HelpNumber,
							   FullName = profile != null ? profile.Firstname + " " + profile.Lastname : "N/A",
							   Email = (from m in dc.aspnet_Memberships where m.UserId == h.UserId select m.Email).FirstOrDefault(),
							   PhoneNumber = profile != null ? profile.PhoneNumber : "N/A",
							   Address = address != null ? address.StreetNumber + " " + address.StreetName + ", " + address.City + ", " + address.State + " " + address.Zip : "N/A",
							   Description = h.Description,
							   CreatedOn = h.CreatedOn // Retrieve raw date
						   } by h.HelpNumber into grouped
						   select grouped.First())
						   .OrderByDescending(ticket => ticket.HelpNumber) // Order by HelpNumber in descending order
						   .ToList()
						   .Select(ticket => new
						   {
							   ticket.HelpNumber,
							   ticket.FullName,
							   ticket.Email,
							   ticket.PhoneNumber,
							   ticket.Address,
							   ticket.Description,
							   CreatedOn = ticket.CreatedOn.ToString("MMMM dd, yyyy") // Format date after query execution
						   }).ToList();

			rptTickets.DataSource = tickets;
			rptTickets.DataBind();
		}
	}
}