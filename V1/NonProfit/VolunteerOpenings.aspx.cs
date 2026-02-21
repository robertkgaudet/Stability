using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_NonProfit_VolunteerOpenings : BaseWebForm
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
	public string urlFriendlyName = string.Empty;
	public string causePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["causePhotoFolder"].ToString();
	protected void Page_Load(object sender, EventArgs e)
	{
		ucTeamFooter.PageName = "volunteerOpportunities";
		ucTeamHeader.PageName = "Volunteer Opportunities";

		#region HEADER PROPERTIES
		////////////////////////
		//BEGIN HEADER PROPERTIES
		////////////////////////

		organizationId = Request.QueryString["organizationId"];
		urlFriendlyName = Request.QueryString["urlFriendlyName"];
		_coverImage = causePhotoFolder + "businesscoverimage.png";
        string squareLogo = "/V1/Images/Logo-Placeholder.png";
		if (String.IsNullOrEmpty(organizationId) && String.IsNullOrEmpty(urlFriendlyName))
		{
			Response.Write("No Organization Id Was Provided. Contact site administrators at Support@Stability.org.");
			Response.End();
		}

		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		Organization organization;
		if (!String.IsNullOrEmpty(urlFriendlyName))
		{
			organization = (from o in dc.Organizations
							where o.URLFriendlyName == urlFriendlyName
							select o).SingleOrDefault();
			organizationId = organization.OrganizationId.ToString();
		}
		else
		{
			organization = (from o in dc.Organizations
							where o.OrganizationId == new Guid(organizationId)
							select o).SingleOrDefault();
		}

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

            Master.PageTitle = organization.Name + " Volunteer Openings";
			Master.PageDescription = organization.Description;
			Master.FbDescription = organization.Description;
			Master.FbImage = _coverImage;
			Master.FbSite_name = organization.Name + " Volunteer Openings";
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

		hypOpeningsByDate.NavigateUrl = "/V1/NonProfit/DeploymentTeams.aspx?organizationId=" + organizationId;

		BindSpecificVolunteerOpeningsForCauses();
	}

	private void BindSpecificVolunteerOpeningsForCauses()
	{
		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
		{
			// Fetch causes
			var causes = (from oe in dc.OrganizationEvents
						  join ev in dc.Events on oe.EventId equals ev.EventId
						  join o in dc.Organizations on oe.OrganizationId equals o.OrganizationId
						  join et in dc.EventTypes on ev.EventTypeId equals et.EventTypeId
						  where oe.OrganizationId == new Guid(organizationId)
						  && oe.IsActive == true
						  && ev.IsActive == true
						  orderby ev.BeginDate descending
						  select new
						  {
							  oe.OrganizationEventId,
							  o.OrganizationId,
							  oe.URLFriendlyCampaignName,
							  oe.CampaignName
						  }).Distinct();

			// Prepare a list to hold all grouped volunteer openings
			var allVolunteerOpenings = new List<object>();
			var today = DateTime.Today;
			var nextWeek = today.AddDays(14);

			// Loop through each cause and fetch grouped positions
			foreach (var cause in causes)
			{
				var groupedVolunteerOpenings = from po in dc.Positions
											   join o in dc.Organizations on po.OrganizationId equals o.OrganizationId
											   join oep in dc.OpenPositions on po.PositionId equals oep.PositionId
											   join oepPhoto in dc.OrganizationEventPhotos on oep.OrganizationEventId equals oepPhoto.OrganizationEventId into photos
											   let firstPhoto = photos.FirstOrDefault() // Select only the first photo
											   join p in dc.Photos on firstPhoto.PhotoId equals p.PhotoId into photoDetails
											   from photoDetail in photoDetails.DefaultIfEmpty()
											   where oep.OrganizationEventId == cause.OrganizationEventId
											   && oep.IsDeleted == false
												&& oep.DeploymentDate >= today
											   group new { oep, photoDetail } by new
											   {
												   o.LogoSquare,
												   po.PositionId,
												   po.OrganizationId,
												   po.Name,
												   po.Description,
												   po.RequiresCertification,
												   po.RequiresDeployment,
												   po.RequiresTraining,
												   po.DeploymentStatus,
												   PhotoFilename = photoDetail.Filename ?? "stabilityevent.png"
											   } into g
											   select new
											   {
												   LogoSquare = g.Key.LogoSquare,
												   PositionId = g.Key.PositionId,
												   OrganizationId = g.Key.OrganizationId,
												   PositionName = g.Key.Name,
												   PositionDescription = g.Key.Description,
												   RequiresCertification = g.Key.RequiresCertification,
												   RequiresDeployment = g.Key.RequiresDeployment,
												   RequiresTraining = g.Key.RequiresTraining,
												   DeploymentStatus = g.Key.DeploymentStatus,
												   NumberOfOpenings = g.Count(),
												   DeploymentName = cause.CampaignName,
												   UrlFriendlyDeploymentName = cause.URLFriendlyCampaignName,
												   PhotoFilename = causePhotoFolder + g.Key.PhotoFilename
											   };

				// Add the grouped volunteer openings to the list
				allVolunteerOpenings.AddRange(groupedVolunteerOpenings);
			}

			if (allVolunteerOpenings.Count > 0)
			{
				divSpecificVolunteerOpenings.Visible = true;
				rptSpecificVolunteerOpenings.DataSource = allVolunteerOpenings;
				rptSpecificVolunteerOpenings.DataBind();
				phNoOpeningsMessage.Visible = false;
			}
			else
			{
				//divSpecificVolunteerOpenings.Visible = false;
				phNoOpeningsMessage.Visible = true;
			}
		}
	}

	protected void rptSpecificVolunteerOpenings_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			var dataItem = e.Item.DataItem;

			// Find controls
			var hypMasonryItem = (HyperLink)e.Item.FindControl("hypMasonryItem");
			var imgLogoSquare = (Image)e.Item.FindControl("imgLogoSquare");
			var litDeploymentName = (Literal)e.Item.FindControl("litDeploymentName");
			var litPositionName = (Literal)e.Item.FindControl("litPositionName");
			var litNumberOfOpenings = (Literal)e.Item.FindControl("litNumberOfOpenings");
			var litRequiresCertification = (Literal)e.Item.FindControl("litRequiresCertification");
			var litRequiresDeployment = (Literal)e.Item.FindControl("litRequiresDeployment");

			// Set values
			litDeploymentName.Text = DataBinder.Eval(dataItem, "DeploymentName").ToString();
			litPositionName.Text = DataBinder.Eval(dataItem, "PositionName").ToString();
			litNumberOfOpenings.Text = string.Format("{0} Days Needed", DataBinder.Eval(dataItem, "NumberOfOpenings"));
			litRequiresCertification.Text = (bool)DataBinder.Eval(dataItem, "RequiresCertification") ? "Certification Required" : "No Certification";
			object dsObj = DataBinder.Eval(dataItem, "DeploymentStatus");
			int deploymentStatus = 0;
			if (dsObj != null && dsObj != DBNull.Value)
			{
				// TryParse from string to guard against unexpected types
				int parsed;
				if (!Int32.TryParse(dsObj.ToString(), out parsed))
				{
					// fallback if the value is a boxed int (TryParse would still succeed),
					// otherwise keep default 0 for unknown/empty values
					try
					{
						parsed = Convert.ToInt32(dsObj);
					}
					catch
					{
						parsed = 0;
					}
				}
				deploymentStatus = parsed;
			}
			switch (deploymentStatus)
			{
				case 1:
					litRequiresDeployment.Text = "Remote Only";
					break;
				case 2:
					litRequiresDeployment.Text = "Deployment Is Required";
					break;
				case 3:
					litRequiresDeployment.Text = "Can be Remote or Deployed";
					break;
				default:
					litRequiresDeployment.Text = "Unknown Deployment Status";
					break;
			}
			// Set the LogoSquare image URL
			imgLogoSquare.ImageUrl = DataBinder.Eval(dataItem, "LogoSquare") != null ? "/site/Images/Logos/" + DataBinder.Eval(dataItem, "LogoSquare").ToString() : "/V1/Images/stability-logo.png";

			// Set hyperlink target
			///V1/NonProfit/TeamRole.aspx?ProgramId=&organizationId=79305f85-3816-46a8-911f-0d7e3e227c32&positionId=ea3da8c5-1ea8-4e4c-9d2d-54a05d77e0f7
			hypMasonryItem.NavigateUrl = string.Format("/V1/NonProfit/TeamRole.aspx?ProgramId=&organizationId={0}&positionId={1}", DataBinder.Eval(dataItem, "OrganizationId"), DataBinder.Eval(dataItem, "PositionId"));
		}
	}
}