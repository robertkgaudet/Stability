using Stripe;
using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class V1_NonProfit_TeamPartners : BaseWebForm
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
	public string programId = string.Empty;
	public bool isOwner = false;
	public bool isTeamAdministrator = false;
	public bool isSiteAdministrator = false;


	public List<Partner> AcceptedPartners { get; set; }
	public List<Partner> RequestsToAccept { get; set; }
	public List<Partner> RequestsSent { get; set; }
	protected void Page_Load(object sender, EventArgs e)
	{
		if(!IsPostBack)
		{
			pendingRequestsToAcceptContainer.Visible = false;
			pendingRequestsSentContainer.Visible = false;
			ucTeamHeader.PageName = "partnerOrganizations";
			ucTeamFooter.PageName = "partnerOrganizations";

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

				Master.PageTitle = organization.Name + " Partners on Stability";
				Master.PageDescription = organization.Name + " Team Partners on Stability";
				Master.FbDescription = organization.Name + " Team Partners on Stability";
				Master.FbImage = _coverImage;
				Master.FbSite_name = organization.Name + " Partners on Stability";
				ucTeamHeader.URLFriendlyPageName = organization.URLFriendlyName;
			}

			_teamName = organization.Name;
			ucTeamFooter.TeamName = organization.Name;
			ucTeamFooter.OrganizationId = organizationId;
			ucTeamHeader.OrganizationId = organizationId;
			ucTeamHeader.TeamLogo = squareLogo;
			Master.FbImageType = "image/jpg";
			Master.FbURL = Request.Url.AbsoluteUri;
			#endregion

			if(User.Identity.IsAuthenticated)
			{ 
				isSiteAdministrator = User.IsInRole("Administrator");

				isTeamAdministrator = dc.UserOrganizations
					.Any(uo => uo.OrganizationId == new Guid(organizationId) 
					&& uo.UserId == userId
					&& uo.IsTeamAdministrator == true
					&& (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending));
			}

			isOwner = IsUserOwner(dc);

			AcceptedPartners = new List<Partner>();
			RequestsToAccept = new List<Partner>();
			RequestsSent = new List<Partner>();


			if (isOwner || isSiteAdministrator || isTeamAdministrator)
			{ 
				// Hide or show headers and tables based on ownership
				pendingRequestsToAcceptContainer.Visible = true;
				pendingRequestsSentContainer.Visible = true;
			}

			LoadAcceptedPartners();
			LoadPendingPartners();

			// Bind data to tables
			BindTable(AcceptedPartnersRepeater, AcceptedPartners, AcceptedPartnersEmptyRow);
			BindTable(RequestsToAcceptRepeater, RequestsToAccept, RequestsToAcceptEmptyRow);
			BindTable(RequestsSentRepeater, RequestsSent, RequestsSentEmptyRow);
		}

	}
	private bool IsUserOwner(CrowdReliefDBDataContext dc)
	{
		if (User.Identity.IsAuthenticated)
		{
			var userOrganizationOwner = (from uo in dc.UserOrganizations
										 join o in dc.Organizations on uo.OrganizationId equals o.OrganizationId
										 where o.OwnerId == new Guid(Membership.GetUser().ProviderUserKey.ToString()) &&
											   (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending) &&
											   uo.OrganizationId == new Guid(organizationId)
										 select o).Take(1).SingleOrDefault();

			return userOrganizationOwner != null;
		}
		return false;
	}

	private void BindTable(Repeater repeater, List<Partner> dataSource, HtmlTableRow emptyRow)
	{
		repeater.DataSource = dataSource;
		repeater.DataBind();
		emptyRow.Visible = dataSource.Count == 0;
	}

	private void LoadPendingPartners()
	{
		Guid organizationId = new Guid(Request.QueryString["organizationId"]);
		Guid pendingStatusId = new Guid("1d330c37-ca5c-48a0-b04d-9fc4d4333c44");

		using (var db = new CrowdReliefDBDataContext())
		{
			// Fetch pending requests to accept
			var requestsToAcceptRaw = (from oo in db.OrganizationOrganizations
									   join o in db.Organizations on oo.RequestingOrganizationId equals o.OrganizationId
									   where oo.AcceptingOrganizationId == organizationId &&
											 oo.OrganizationOrganizationStatusId == pendingStatusId
									   select new
									   {
										   oo.OrganizationOrganizationId,
										   o.Name,
										   o.LogoSquare,
										   o.URLFriendlyName,
										   o.Description
									   }).ToList();

			// Fetch pending requests sent
			var requestsSentRaw = (from oo in db.OrganizationOrganizations
								   join o in db.Organizations on oo.AcceptingOrganizationId equals o.OrganizationId
								   where oo.RequestingOrganizationId == organizationId &&
										 oo.OrganizationOrganizationStatusId == pendingStatusId
								   select new
								   {
									   oo.OrganizationOrganizationId,
									   o.Name,
									   o.LogoSquare,
									   o.URLFriendlyName,
									   o.Description
								   }).ToList();

			// Process data in memory
			RequestsToAccept = requestsToAcceptRaw
				.Select(p => new Partner
				{
					OrganizationOrganizationId = p.OrganizationOrganizationId,
					Name = p.Name,
					LogoSquare = !string.IsNullOrEmpty(p.LogoSquare)
						? "/site/Images/Logos/" + p.LogoSquare
						: "/V1/Images/Logo-Placeholder.png",
					URLFriendlyName = p.URLFriendlyName,
					Description = p.Description
				}).ToList();

			RequestsSent = requestsSentRaw
				.Select(p => new Partner
				{
					OrganizationOrganizationId = p.OrganizationOrganizationId,
					Name = p.Name,
					LogoSquare = !string.IsNullOrEmpty(p.LogoSquare)
						? "/site/Images/Logos/" + p.LogoSquare
						: "/V1/Images/Logo-Placeholder.png",
					URLFriendlyName = p.URLFriendlyName,
					Description = p.Description
				}).ToList();

			// Load additional details for each partner
			LoadPartnerDetails(RequestsToAccept);
			LoadPartnerDetails(RequestsSent);
		}
	}

	private void LoadPartnerDetails(List<Partner> partners)
	{
		using (var db = new CrowdReliefDBDataContext())
		{
			foreach (var partner in partners)
			{

				// Fetch member count
				partner.MemberCount = db.UserOrganizations
					.Count(uo => uo.OrganizationId == partner.OrganizationOrganizationId);

				// Summarize rank
				var rank = db.OrganizationUserRankings
					.Where(r => r.OrganizationId == partner.OrganizationOrganizationId)
					.GroupBy(r => r.OrganizationId)
					.Select(g => new
					{
						TotalPoints = g.Sum(r => r.TotalPoints),
						RankPosition = g.Min(r => r.RankPosition),
						SkillsScore = g.Sum(r => r.SkillsScore),
						ResourcesScore = g.Sum(r => r.ResourcesScore)
					})
					.FirstOrDefault();

				if (rank != null)
				{
					partner.RankSummary = string.Format(
						"Points: {0}, Rank: {1}, Skills: {2}, Resources: {3}",
						rank.TotalPoints,
						rank.RankPosition,
						rank.SkillsScore,
						rank.ResourcesScore
					);
				}
				else
				{
					partner.RankSummary = "No rank data available.";
				}
			}
		}
	}

	private void LoadAcceptedPartners()
	{
		Guid organizationId = new Guid(Request.QueryString["organizationId"]);
		Guid confirmedStatusId = new Guid("3C3E056B-F90E-4EA7-B338-353FBC5EC499");

		using (var db = new CrowdReliefDBDataContext())
		{
			// Fetch accepted partners where organizationId is the RequestingOrganizationId
			var acceptedAsRequester = (from oo in db.OrganizationOrganizations
									   join o in db.Organizations on oo.AcceptingOrganizationId equals o.OrganizationId
									   where oo.RequestingOrganizationId == organizationId &&
											 oo.OrganizationOrganizationStatusId == confirmedStatusId
									   select new Partner
									   {
										   OrganizationOrganizationId = oo.OrganizationOrganizationId,
										   Name = o.Name,
										   IsDonatedResourceShare = oo.IsDonatedResourceShare,
										   LogoSquare = o.LogoSquare,
										   URLFriendlyName = o.URLFriendlyName,
										   Description = o.Description
									   }).ToList();

			// Fetch accepted partners where organizationId is the AcceptingOrganizationId
			var acceptedAsAccepter = (from oo in db.OrganizationOrganizations
									  join o in db.Organizations on oo.RequestingOrganizationId equals o.OrganizationId
									  where oo.AcceptingOrganizationId == organizationId &&
											oo.OrganizationOrganizationStatusId == confirmedStatusId
									  select new Partner
									  {
										  OrganizationOrganizationId = oo.OrganizationOrganizationId,
										  Name = o.Name,
										  IsDonatedResourceShare = oo.IsDonatedResourceShare,
										  LogoSquare = o.LogoSquare,
										  URLFriendlyName = o.URLFriendlyName,
										  Description = o.Description
									  }).ToList();

			// Combine both accepted partner queries in memory
			AcceptedPartners = acceptedAsRequester.Concat(acceptedAsAccepter)
				.Select(p => new Partner
				{
					OrganizationOrganizationId = p.OrganizationOrganizationId,
					Name = p.Name,
					IsDonatedResourceShare = p.IsDonatedResourceShare,
					LogoSquare = !string.IsNullOrEmpty(p.LogoSquare)
						? "/site/Images/Logos/" + p.LogoSquare
						: "/V1/Images/Logo-Placeholder.png",
					URLFriendlyName = p.URLFriendlyName,
					Description = p.Description
				}).ToList();

			// Load additional details for each partner
			LoadPartnerDetails(AcceptedPartners);
		}
	}
	[WebMethod]
	public static string HandlePartnerAction(string action, string organizationOrganizationId)
	{
		try
		{
			using (var db = new CrowdReliefDBDataContext())
			{
				Guid partnershipId;
				if (!Guid.TryParse(organizationOrganizationId, out partnershipId))
				{
					return "Invalid partnership ID.";
				}

				var partnership = db.OrganizationOrganizations
					.FirstOrDefault(oo => oo.OrganizationOrganizationId == partnershipId);

				if (partnership == null)
				{
					return "Partnership not found.";
				}

				if (action == "accept-partner")
				{
					// Update the partnership status to "confirmed"
					partnership.OrganizationOrganizationStatusId = new Guid("3C3E056B-F90E-4EA7-B338-353FBC5EC499"); // Confirmed status
					partnership.AcceptedOn = DateTime.Now;
					partnership.IsDonatedResourceShare = false;

					db.SubmitChanges();
					return "Partnership accepted successfully.";
				}
				else if (action == "delete-partner")
				{
					// Delete the partnership
					db.OrganizationOrganizations.DeleteOnSubmit(partnership);
					db.SubmitChanges();
					return "Partnership deleted successfully.";
				}
				else
				{
					return "Invalid action.";
				}
			}
		}
		catch (Exception ex)
		{
			return "An error occurred: " + ex.Message;
		}
	}

	[WebMethod]
	public static bool ToggleResourceSharing(string organizationOrganizationId)
	{
		try
		{
			using (var db = new CrowdReliefDBDataContext())
			{
				Guid partnershipId;
				if (!Guid.TryParse(organizationOrganizationId, out partnershipId))
				{
					return false; // Invalid ID
				}

				var partnership = db.OrganizationOrganizations
					.FirstOrDefault(o => o.OrganizationOrganizationId == partnershipId);

				if (partnership != null)
				{
					if (partnership.IsDonatedResourceShare == null)
					{
						partnership.IsDonatedResourceShare = true;
					}
					else
					{
						// Toggle the IsDonatedResourceShare flag
						partnership.IsDonatedResourceShare = !partnership.IsDonatedResourceShare;
					}
					db.SubmitChanges();
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			// Log the exception (optional)
		}
		return false;
	}


	protected void AcceptedPartnersRepeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			var btnShareResources = (HtmlButton)e.Item.FindControl("btnShareResources");
			var lblResourceSharing = (Label)e.Item.FindControl("ResourceSharingLabel");
			var btnDelete = (HtmlButton)e.Item.FindControl("btnDelete");
			// Get the current data item
			var partner = (Partner)e.Item.DataItem;

			bool? isDontedResourceSharing = false;
			if (partner.IsDonatedResourceShare != null)
			{ 
				isDontedResourceSharing = partner.IsDonatedResourceShare;
			}

			if (isOwner || isSiteAdministrator || isTeamAdministrator)
			{
				// Show or hide controls based on IsDonatedResourceShare
				if ((bool)isDontedResourceSharing)
				{
					lblResourceSharing.Visible = true;
					btnShareResources.Visible = false;
					btnDelete.Disabled = true;
					btnDelete.InnerText = "Resource Sharing";
					btnDelete.Attributes.Add("data-toggle", "tooltip");
					btnDelete.Attributes.Add("title", "This relationship cannot be removed because you have started resource sharing.");
				}
				else
				{
					lblResourceSharing.Visible = false;
					btnShareResources.Visible = true;
					btnDelete.Visible = true;
				}
			}
			else
			{
				if ((bool)isDontedResourceSharing)
				{
					lblResourceSharing.Visible = true;
				}
				btnDelete.Visible = false;
				btnShareResources.Visible = false;
			}
		}
	}


	public class Partner
	{
		public Guid OrganizationOrganizationId { get; set; }
		public bool? IsDonatedResourceShare { get; set; }
		public string Name { get; set; }
		public string LogoSquare { get; set; }
		public string URLFriendlyName { get; set; }
		public string Description { get; set; }
		public int MemberCount { get; set; }
		public string RankSummary { get; set; }
	}
	protected void imgLogo_Click(object sender, ImageClickEventArgs e)
	{
		ImageButton button = (ImageButton)sender;
		string parameter = button.CommandArgument;

		Response.Redirect("/V1/NonProfit/Default.aspx?organizationId=" + parameter);
	}
}