using Newtonsoft.Json;
using System;
using System.Activities;
using System.Activities.Expressions;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Twilio.TwiML.Messaging;

public partial class site_Default : System.Web.UI.Page
{
	public string organizationId = string.Empty;
	public string organizationName = string.Empty;
	public string urlFriendlyName = string.Empty;
	public string publicEmailAddress = string.Empty;
	public string publicPhoneNumber = string.Empty;
	public string facebookURL = string.Empty;
	public string facebookGroupURL = string.Empty;
	public string twitterURL = string.Empty;
	public string instagramURL = string.Empty;
	public string youtubeURL = string.Empty;
	public string pageTitle = string.Empty;
	public string pageDescription = string.Empty;
	public string causePhotoFolder = string.Empty;
	public string organizationDonationLink = string.Empty;
	public string organizationVolunteerLink = string.Empty;
	public string mapApiKey = ConfigurationManager.AppSettings["mapApiKey"].ToString();
	public bool showDeploymentMap = true;
	protected void Page_Load(object sender, EventArgs e)
	{
		if(!IsPostBack)
		{
			try
			{
				organizationId = Request.QueryString["organizationId"];
				urlFriendlyName = Request.QueryString["urlFriendlyName"];
				causePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["causePhotoFolder"].ToString();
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
				}
				else
				{
					organization = (from o in dc.Organizations
									where o.OrganizationId == new Guid(organizationId)
									select o).SingleOrDefault();
				}

				if (organization != null)
				{
					this.Master.PageTitle = organization.Name;
					this.Master.FbSite_name = organization.Name;
					this.Master.PageDescription = organization.Description;
					this.Master.FbDescription = organization.Description;
					btnSubmit.Text = "Join " + organization.Name;

					organizationId = organization.OrganizationId.ToString();
					publicEmailAddress = organization.PublicEmail;
					publicPhoneNumber = organization.PublicPhoneNumber;
					facebookURL = organization.FacebookURL;
					facebookGroupURL = organization.FacebookGroupURL;
					instagramURL = organization.InstagramURL;
					twitterURL = organization.TwitterURL;
					youtubeURL = organization.YouTubeURL;
					organizationName = organization.Name;

					pageTitle = organization.Name;
					pageDescription = organization.Description;
					litDescription.Text = organization.Description;
					litOrgName.Text = organization.Name;
					litMission.Text = organization.PurposeMission;
					litHistory.Text = organization.History;
					litAboutUs.Text = organization.AFewWordsAboutUs;
					litProgramOverview.Text = organization.ProgramsOverview;

					if (!String.IsNullOrEmpty(organization.DonationURL))
					{
						organizationDonationLink = organization.DonationURL;
					}

					var isSingleParent = (from o in dc.Organizations
										  where (o.ParentOrganizationId == organization.OrganizationId || o.OrganizationId == organization.OrganizationId)
										  select o).Count();
				
					//var isSameSingleParent = (from o in dc.Organizations
					//					  where (o.ParentOrganizationId == null &&
					//					  o.OrganizationId == organization.OrganizationId)
					//					  select o).Count();

					//int parentCount = isSameSingleParent + isSingleParent;

					if (isSingleParent <= 1)
					{
						//No parentid remove the map and search features.
						divMultipleOrgJoinRow.Visible = false;
						mapSearchLogic.Visible = false;
						divOneOrgJoinRow.Visible = true;
					}
					else
					{ 
						divMultipleOrgJoinRow.Visible = true;
						mapSearchLogic.Visible = true;
						divOneOrgJoinRow.Visible = false;
					}


					//Show the help button at the top.
					if (organization.RespondToTickets != null && organization.RespondToTickets == true)
					{
						//Show a button allowing users to request help.
						divJoin.Attributes.Add("class", "col-md-6");
						divGetHelp.Visible = true;
						btnHelp.NavigateUrl = "https://www.stability.org/GetHelp/" + organization.URLFriendlyName;
						btnHelp.Text = "Request Help from <br> " + organization.Name;
					}
					else
					{
						divJoin.Attributes.Add("class", "col-md-12");
					}

	//				imgCover.ImageUrl = "aid/images/slider/slide3.jpg";
					if (!String.IsNullOrEmpty(organization.CoverImage))
					{
	//					imgCover.ImageUrl = causePhotoFolder + organization.CoverImage;
					}
					// Conditionally render email
					if (!string.IsNullOrEmpty(publicEmailAddress))
					{
						litEmail.Text = string.Format("<p><i class=\"fa fa-envelope-o\" style=\"color: white; margin-right:10px;\"></i><a href=\"mailto:{0}\">{0}</a></p>", publicEmailAddress);
					}

					// Conditionally render phone
					if (!string.IsNullOrEmpty(publicPhoneNumber))
					{
						litPhone.Text = string.Format("<p><i class=\"fa fa-phone\" style=\"color: white; margin-right:10px;\"></i><a href=\"tel:{0}\">{0}</a></p>", publicPhoneNumber);
					}

					// Generate header-top links
					var headerLinksHtml = new System.Text.StringBuilder();

					if (!string.IsNullOrEmpty(facebookURL))
					{
						headerLinksHtml.Append("<li><a href=\"" + facebookURL + "\"><i class=\"fa fa-facebook\"></i></a></li>");
					}
					if (!string.IsNullOrEmpty(facebookGroupURL))
					{
						headerLinksHtml.Append("<li><a href=\"" + facebookGroupURL + "\"><i class=\"fa fa-facebook\"></i></a></li>");
					}
					if (!string.IsNullOrEmpty(instagramURL))
					{
						headerLinksHtml.Append("<li><a href=\"" + instagramURL + "\"><i class=\"fa fa-instagram\"></i></a></li>");
					}
					if (!string.IsNullOrEmpty(twitterURL))
					{
						headerLinksHtml.Append("<li><a href=\"" + twitterURL + "\"><i class=\"fa fa-twitter\"></i></a></li>");
					}
					if (!string.IsNullOrEmpty(youtubeURL))
					{
						headerLinksHtml.Append("<li><a href=\"" + youtubeURL + "\"><i class=\"fa fa-youtube\"></i></a></li>");
					}

					// Wrap the links in a <ul> tag
					if (headerLinksHtml.Length > 0)
					{
						headerLinksHtml.Insert(0, "<ul>");
						headerLinksHtml.Append("</ul>");
					}

					// Set the generated HTML to the Literal control
					litHeaderLinks.Text = headerLinksHtml.ToString();

					var programs = from p in dc.Programs
								   join op in dc.OrganizationPrograms on p.ProgramId equals op.ProgramId
								   where op.OrganizationId == new Guid(organizationId)
								   orderby p.Order
								   select p;

					if(programs.Count() == 0)
					{
						divProgram.Visible = false;
					}

					rptPrograms.DataSource = programs;
					rptPrograms.DataBind();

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

									  o.DonationURL,

									  EventTypeName = et.Name,

									  DisasterDescription = ev.Description,
									  disasterDate = ev.BeginDate,
									  disasterName = ev.Name,
									  urlFriendlyDisasterName = ev.URLFriendlyName,

									  oe.VolunteerURL,
									  oe.URLFriendlyCampaignName,
									  oe.MissionPurpose,
									  deploymentName = oe.CampaignName,
									  urlFriendlyDeploymentName = oe.URLFriendlyCampaignName

								  }).Distinct();

					divCauses.Visible = true;
					divActiveDeployments.Visible = true;

					if (causes.Count() == 0)
					{
						//divDeployments.Visible = false;
						divCauses.Visible = false;
						divActiveDeployments.Visible = false;
						showDeploymentMap = false; //hide the google map urls.
					}
					else
					{
						divCauses.Visible = true;
						divActiveDeployments.Visible = true;
						Master.LinkVolunteerOpportunities = Request.RawUrl + "#VolunteerOpenings";
					}

					rptGalleryMenu.DataSource = causes;
					rptGalleryMenu.DataBind();

					//rptCauseSlider.DataSource = causes;
					//rptCauseSlider.DataBind();

					rptVolunteerOpportunities.DataSource = causes;
					rptVolunteerOpportunities.DataBind();

					rptDisasters.DataSource = causes.Distinct();
					rptDisasters.DataBind();

					var photos = from oep in dc.OrganizationEventPhotos
								 join oe in dc.OrganizationEvents on oep.OrganizationEventId equals oe.OrganizationEventId
								 join p in dc.Photos on oep.PhotoId equals p.PhotoId
								 where oe.OrganizationId.Equals(organizationId) && oep.IsCover == false
								 select new { oe.CampaignName, p.Filename };

					gallery.Visible = false;
					Master.ShowGallery = false;
					if (photos.Count() > 0)
					{
						rptGalleryGrid.DataSource = photos;
						rptGalleryGrid.DataBind();
						gallery.Visible = true;
						Master.ShowGallery = true;
					}

					var organizations = from o in dc.Organizations
										where o.IsActive == true
										&& o.IsWebsiteActive == true
										select new { o.Name, o.ProxyWebsiteURL, o.OrganizationId, o.URLFriendlyName };

					rptTicker.DataSource = organizations;
					rptTicker.DataBind();

					var team = (from p in dc.Profiles
								join m in dc.aspnet_Memberships on p.UserId equals m.UserId
								join uo in dc.UserOrganizations on p.UserId equals uo.UserId
								where uo.OrganizationId == new Guid(organizationId)
								&& (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
								&& (uo.IsVolunteerCoordinator || uo.IsTeamAdministrator)
								&& m.IsLockedOut == false
								&& m.IsApproved == true
								orderby uo.IsVolunteerCoordinator descending, uo.IsTeamAdministrator descending
								select new
								{
									fullname = p.Firstname + " " + p.Lastname,
									p.Title,
									p.UserId,
									IsOwner = false // Default to false for non-owner users
								}).ToList();

					// Add the owner user to the team results
					var ownerUser = (from p in dc.Profiles
									 join m in dc.aspnet_Memberships on p.UserId equals m.UserId
									 join o in dc.Organizations on p.UserId equals o.OwnerId
									 where o.OrganizationId == new Guid(organizationId)
									 && m.IsLockedOut == false
									 && m.IsApproved == true
									 select new
									 {
										 fullname = p.Firstname + " " + p.Lastname,
										 p.Title,
										 p.UserId,
										 IsOwner = true // Mark as owner
									 }).SingleOrDefault();

					if (ownerUser != null)
					{
						team.Insert(0, ownerUser); // Insert the owner user at the front of the list
					}

					rptTeam.DataSource = team;
					rptTeam.DataBind();

					// Count users in each role
					var roleCounts = (from uo in dc.UserOrganizations
									  where uo.OrganizationId == new Guid(organizationId)
									  && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
									  group uo by new { uo.IsOwner, uo.IsVolunteerCoordinator, uo.IsTeamAdministrator } into g
									  select new
									  {
										  IsOwner = g.Key.IsOwner,
										  IsVolunteerCoordinator = g.Key.IsVolunteerCoordinator,
										  IsTeamAdministrator = g.Key.IsTeamAdministrator,
										  Count = g.Count()
									  }).ToList();

					int ownerCount = roleCounts.Where(r => r.IsOwner).Sum(r => r.Count);
					int volunteerCoordinatorCount = roleCounts.Where(r => r.IsVolunteerCoordinator).Sum(r => r.Count);
					int teamAdministratorCount = roleCounts.Where(r => r.IsTeamAdministrator).Sum(r => r.Count);

					// Pass counts to the legend
					litOwnerCount.Text = ownerCount.ToString();
					litVolunteerCoordinatorCount.Text = volunteerCoordinatorCount.ToString();
					litTeamAdministratorCount.Text = teamAdministratorCount.ToString();

					BindVideoSlider(organizationId);
					LoadChildOrganizations(organizationId);
					LoadPartners(organizationId);
					BindSpecificVolunteerOpeningsForCauses();
					LoadImpactNumbersArea(organizationId);
				}
				else
				{
					Response.Write("No Organization found. Contact site administrators at Support@Stability.org.");
					Response.End();
				}
			
			}
			catch(Exception ex)
			{
				Response.StatusCode = 500;
				Response.ContentType = "text/html";
				WriteExceptionDetails(Response, ex);  // call the helper method

				// Request details
				Response.Write("<hr/><strong>Request Info:</strong><br/>");
				Response.Write("URL: " + Request.Url + "<br/>");
				Response.Write("Method: " + Request.HttpMethod + "<br/>");
				Response.Write("User Agent: " + Request.UserAgent + "<br/>");
				Response.Write("IP Address: " + Request.UserHostAddress + "<br/>");

				// Server environment
				Response.Write("<hr/><strong>Server Environment:</strong><br/>");
				Response.Write("Machine Name: " + Environment.MachineName + "<br/>");
				Response.Write("App Domain: " + AppDomain.CurrentDomain.FriendlyName + "<br/>");
				Response.Write("Base Directory: " + AppDomain.CurrentDomain.BaseDirectory + "<br/>");
			}
		}
	}

	private void WriteExceptionDetails(HttpResponse response, Exception ex)
	{
		int level = 0;
		Exception current = ex;
		while (current != null)
		{
			response.Write("<hr/><strong>Exception Level " + level + ":</strong><br/>");
			response.Write("Message: " + current.Message + "<br/>");
			response.Write("Stack Trace: " + current.StackTrace + "<br/>");
			response.Write("Source: " + current.Source + "<br/>");
			response.Write("Target Site: " + current.TargetSite + "<br/>");
			response.Write("HResult: " + current.HResult + "<br/>");

			if (current.Data != null && current.Data.Count > 0)
			{
				response.Write("Data:<br/>");
				foreach (DictionaryEntry entry in current.Data)
				{
					response.Write("&nbsp;&nbsp;" + entry.Key + ": " + entry.Value + "<br/>");
				}
			}

			current = current.InnerException;
			level++;
			if (current != null)
			{
				response.Write("<br/>--- Inner Exception ---<br/>");
			}
		}
	}

	private void LoadImpactNumbersArea(string organizationId)
	{

		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
		{
			var organizationEvents = from oe in dc.OrganizationEvents
									 where oe.OrganizationId == new Guid(organizationId)
									 select new { oe.VolunteerHourlyRate, oe.OrganizationEventId };

			decimal? totalCauseVolunteerValue = 0;
			decimal? causeVolunteerValue = 0;
			int totalVolunteerHours = 0;

			// We're looping here to get the rate paid per deployment.
			foreach (var organizationEvent in organizationEvents)
			{
				var result = dc.GetTotalHoursByCause(organizationEvent.OrganizationEventId).FirstOrDefault();

				if (result != null && result.TotalHours.HasValue)
				{
					decimal parsedVolunteerHour = result.TotalHours.Value;
					decimal hourlyRate = organizationEvent.VolunteerHourlyRate ?? 0;

					totalVolunteerHours += Convert.ToInt32(Math.Floor(parsedVolunteerHour));
					causeVolunteerValue += parsedVolunteerHour * hourlyRate;
				}
			}


			if (causeVolunteerValue.HasValue)
			{
				// Round to 2 decimal places if not null
				causeVolunteerValue = Math.Round(causeVolunteerValue.Value, 2);
			}
			else
			{
				// Default to 0 if null
				causeVolunteerValue = 0;
			}
			CultureInfo culture = new CultureInfo("en-US");
			litVolunteerFinancialImpact.Text = string.Format(culture, "{0:C}", causeVolunteerValue);
			litVolunteerHours.Text = string.Format(culture, "{0:N0}", totalVolunteerHours);

			var totalVolunteers = (from org in dc.UserOrganizations
								   where org.OrganizationId == new Guid(organizationId)
								   && (org.Status == (int)RequestStatus.Approved
								   || org.Status == (int)RequestStatus.Pending)
								   select org).Distinct().Count();

			litTotalVolunteers.Text = totalVolunteers.ToString();

			var deployments = from org in dc.Organizations
							  join oe in dc.OrganizationEvents on org.OrganizationId equals oe.OrganizationId
							  where oe.OrganizationId == new Guid(organizationId)
							  &&
							  org.IsActive == true
							  &&
							  oe.IsActive == true
							  select org;

			litTotalDeployments.Text = deployments.Count().ToString();


		}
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
												   PhotoFilename = "https://www.stability.org/" + causePhotoFolder + g.Key.PhotoFilename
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
			int deploymentStatus = (int)DataBinder.Eval(dataItem, "DeploymentStatus");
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
			string logoSquareUrl = DataBinder.Eval(dataItem, "LogoSquare").ToString();
			if (!string.IsNullOrEmpty(logoSquareUrl))
			{
				imgLogoSquare.ImageUrl = "https://www.stability.org/site/Images/Logos/" + logoSquareUrl;
			}
			else
			{
				imgLogoSquare.Visible = false; // Hide the image if no URL is provided
			}
			// Set hyperlink target
			///V1/NonProfit/TeamRole.aspx?ProgramId=&organizationId=79305f85-3816-46a8-911f-0d7e3e227c32&positionId=ea3da8c5-1ea8-4e4c-9d2d-54a05d77e0f7
			hypMasonryItem.NavigateUrl = string.Format("https://www.stability.org/V1/NonProfit/TeamRole.aspx?ProgramId=&organizationId={0}&positionId={1}", DataBinder.Eval(dataItem, "OrganizationId"), DataBinder.Eval(dataItem, "PositionId"));
		}
	}
	protected void rptChildOrganizations_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			// Get the data item
			RepeaterItem dataItemRpt = (RepeaterItem)e.Item;
			var dataItem = (dynamic)e.Item.DataItem;
			String donationURL = (string)DataBinder.Eval(dataItemRpt.DataItem, "donationURL");

			// Find controls
			var divMasonryItem = (Panel)e.Item.FindControl("divMasonryItem");
			var hypDonate = (HyperLink)e.Item.FindControl("hypDonate");
			var hypJoin = (HyperLink)e.Item.FindControl("hypJoin");
			var hypTeamPage = (HyperLink)e.Item.FindControl("hypTeamPage");
			var imgChildOrganization = (Image)e.Item.FindControl("imgChildOrganization");
			var litChildOrganizationName = (Literal)e.Item.FindControl("litChildOrganizationName");


			//If a donation link exists, use it, otherwise use their URLFriendlyName.
			if(!String.IsNullOrEmpty(donationURL))
			{
				hypDonate.Visible = true;
				hypDonate.NavigateUrl = donationURL;
				hypDonate.Target = "_blank";
			}

			hypTeamPage.NavigateUrl = "https://www.stability.org/team/" + dataItem.URLFriendlyName;
			hypJoin.NavigateUrl = "https://www.stability.org/join/" + dataItem.URLFriendlyName;

			// Set the organization name
			litChildOrganizationName.Text = dataItem.Name;

			// Set the organization logo (fallback to a default image if no logo is provided)
			imgChildOrganization.ImageUrl = !string.IsNullOrEmpty(dataItem.LogoSquare) ? "https://www.stability.org/site/Images/Logos/" + dataItem.LogoSquare : "https://www.stability.org/V1/Images/stability-logo.png";
		}
	}

	private void LoadChildOrganizations(string organizationId)
	{
		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
		{
			// Fetch child organizations
			var childOrganizations = from o in dc.Organizations
									 where o.ParentOrganizationId == new Guid(organizationId)
									 && o.ParentOrganizationId != o.OrganizationId
									 orderby o.Name
									 select new
									 {
										 o.OrganizationId,
										 o.Name,
										 o.LogoSquare,
										 o.Logo,
										 o.URLFriendlyName,
										 o.DonationURL
									 };

			if(childOrganizations.Count() > 0)
			{
				divChildOrganizations.Visible = true;
				// Bind the data to the Repeater
				rptChildOrganizations.DataSource = childOrganizations.ToList();
				rptChildOrganizations.DataBind();
				divPartners.Visible = true;
			}
		}
	}

	private void LoadPartners(string organizationId)
	{
		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
		{
			Guid confirmedStatusId = new Guid("3C3E056B-F90E-4EA7-B338-353FBC5EC499");
			// Fetch accepted partners where organizationId is the RequestingOrganizationId
			var acceptedAsRequester = (from oo in dc.OrganizationOrganizations
									   join o in dc.Organizations on oo.AcceptingOrganizationId equals o.OrganizationId
									   where oo.RequestingOrganizationId == new Guid(organizationId) &&
											 oo.OrganizationOrganizationStatusId == confirmedStatusId
									   orderby oo.IsDonatedResourceShare, oo.AcceptedOn
									   select new
									   {
										   o.Name,
										   o.URLFriendlyName,
										   o.LogoSquare,
										   oo.IsDonatedResourceShare,
										   oo.AcceptedOn,
										   oo.OrganizationOrganizationStatusId,
										   o.Description // Placeholder description
									   }).ToList();

			// Fetch accepted partners where organizationId is the AcceptingOrganizationId
			var acceptedAsAccepter = (from oo in dc.OrganizationOrganizations
									  join o in dc.Organizations on oo.RequestingOrganizationId equals o.OrganizationId
									  where oo.AcceptingOrganizationId == new Guid(organizationId) &&
											oo.OrganizationOrganizationStatusId == confirmedStatusId
									  orderby oo.IsDonatedResourceShare, oo.AcceptedOn
									  select new
									  {
										  o.Name,
										  o.URLFriendlyName,
										  o.LogoSquare,
										  oo.IsDonatedResourceShare,
										  oo.AcceptedOn,
										  oo.OrganizationOrganizationStatusId,
										  o.Description // Placeholder description
									  }).ToList();

			// Combine both accepted partner queries in memory
			var processedPartners = acceptedAsRequester.Concat(acceptedAsAccepter)
				.Select(p => new PartnerDisplay
				{
					LogoSquare = p.LogoSquare,
					URLFriendlyName = p.URLFriendlyName,
					Name = p.Name,
					IsDonatedResourceShare = p.IsDonatedResourceShare,
					AcceptedOn = p.AcceptedOn,
					OrganizationOrganizationStatusId = p.OrganizationOrganizationStatusId,
					Description = p.Description
				}).ToList();

			Master.ShowPartners = false;
			divPartners.Visible = false;
			if (processedPartners.Any())
			{
				divPartners.Visible = true;
				Master.ShowPartners = true;
				// Bind the data to the Repeater
				rptPartners.DataSource = processedPartners;
				rptPartners.DataBind();

			}
		}
	}
	public class PartnerDisplay
	{
		public string Name { get; set; }
		public string LogoSquare { get; set; }
		public string URLFriendlyName { get; set; }
		public bool? IsDonatedResourceShare { get; set; }
		public DateTime? AcceptedOn { get; set; }
		public Guid? OrganizationOrganizationStatusId { get; set; }
		public string Description { get; set; }
	}
	protected void rptPartners_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			// Get the data item
			var dataItem = (dynamic)e.Item.DataItem;
			var hypLogoSquare = (HyperLink)e.Item.FindControl("hypLogoSquare");


			// Find controls
			var imgLogoSquare = (Image)e.Item.FindControl("imgLogoSquare");
			var litDescription = (Literal)e.Item.FindControl("litDescription");
			var litName = (Literal)e.Item.FindControl("litName");
			var litResourceSharing = (Literal)e.Item.FindControl("litResourceSharing");
			var litAcceptedOn = (Literal)e.Item.FindControl("litAcceptedOn");

			// Set the logo (fallback to a default image if no logo is provided)
			imgLogoSquare.ImageUrl = !string.IsNullOrEmpty(dataItem.LogoSquare) ? "https://www.stability.org/site/Images/Logos/" + dataItem.LogoSquare : "https://www.stability.org/V1/Images/stability-logo.png";
			
			// Trim the description if it's longer than 250 characters
			if (dataItem.Description != null && dataItem.Description.Length > 250)
			{
				litDescription.Text = dataItem.Description.Substring(0, 250) + "...";
			}
			else
			{
				litDescription.Text = dataItem.Description;
			}

			hypLogoSquare.NavigateUrl = "https://www.stability.org/team/" + dataItem.URLFriendlyName;

			// Set the name
			litName.Text = dataItem.Name;

			// Set resource sharing status
			litResourceSharing.Text = (dataItem.IsDonatedResourceShare != null && (bool)dataItem.IsDonatedResourceShare) ? "Resource Sharing" : "";

			// Set the accepted date
			litAcceptedOn.Text = dataItem.AcceptedOn != null ? "Partners Since " + ((DateTime)dataItem.AcceptedOn).ToString("MMMM dd, yyyy") : "";
		}
	}

	private void BindVideoSlider(string organizationId)
	{
		// Replace with your actual data context
		using (var dc = new CrowdReliefDBDataContext())
		{
			var videoLinks = from v in dc.VideoLinks
							 where v.OrganizationId == new Guid(organizationId) 
							 && v.VideoTypeId == 2
							 select new
							 {
								 URL = ConvertToEmbedUrl(v.URL), // Convert to embed URL
								 v.Title,
								 v.Description
							 };

			divVideoRow.Visible = false;
			Master.ShowVideos = false;
			if (videoLinks.Count() > 0)
			{
				divVideoRow.Visible = true;
				Master.ShowVideos = true;
				rptVideoSlider.DataSource = videoLinks.ToList();
				rptVideoSlider.DataBind();
			}
		}
	}
	private string ConvertToEmbedUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
			return url;

		Uri uri;
		if (Uri.TryCreate(url, UriKind.Absolute, out uri))
		{
			var query = HttpUtility.ParseQueryString(uri.Query);
			var videoId = query["v"]; // Extract the video ID from the query string
			if (!string.IsNullOrEmpty(videoId))
			{
				return string.Format("https://www.youtube.com/embed/{0}", videoId);
			}
		}

		return url; // Return the original URL if it cannot be converted
	}
	protected void rptVideoSlider_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			// Access the data item
			var video = (dynamic)e.Item.DataItem;

			// Find controls in the Repeater item
			var iframe = (HtmlControl)e.Item.FindControl("iframeVideo");
			if (iframe != null)
			{
				iframe.Attributes["src"] = video.URL; // Set the video URL
			}
			var title = (Literal)e.Item.FindControl("litTitle");
			var description = (Literal)e.Item.FindControl("litDescription");

			// Set properties
			iframe.Attributes["src"] = video.URL;
			title.Text = video.Title;
			description.Text = video.Description;
		}
	}

	protected void btnSubmit_Click(object sender, EventArgs e)
	{
		string county = hfCountyName.Value;
		string state = hfStateName.Value;
		string organizationId = hfReturnedOrganizationId.Value;

		//Lookup the county for the city/zip/state combo /join/RotaryDistrict6940

		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var organization = (from o in dc.Organizations
							join ol in dc.OrganizationLocations on o.OrganizationId equals ol.OrganizationId
							join c in dc.Counties on ol.CountyId equals c.CountyId
							where c.Name == county && c.State == state
							&& o.OrganizationId == new Guid(organizationId)
							select new { o.URLFriendlyName }).Take(1).SingleOrDefault();

		if(organization != null)
		{ 
			//County may not be added to this teams site.
			Response.Redirect("https://www.stability.org/join/" + organization.URLFriendlyName);
		}
	}
	protected void rptTeam_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			RepeaterItem dataItem = (RepeaterItem)e.Item;
			HyperLink hypMasonryItem = (HyperLink)e.Item.FindControl("hypMasonryItem");
			Image imgTeamMember = (Image)e.Item.FindControl("imgTeamMember");
			Literal litName = (Literal)e.Item.FindControl("litName");
			Literal litTitle = (Literal)e.Item.FindControl("litTitle");
			Literal litRoles = (Literal)e.Item.FindControl("litRoles");

			string fullname = (string)DataBinder.Eval(dataItem.DataItem, "fullname");
			string title = (string)DataBinder.Eval(dataItem.DataItem, "Title");
			Guid userId = (Guid)DataBinder.Eval(dataItem.DataItem, "UserId");
			bool isOwner = (bool)DataBinder.Eval(dataItem.DataItem, "IsOwner");

			// Set the profile URL
			hypMasonryItem.NavigateUrl = "https://www.stability.org/V1/Member/Default.aspx?userId=" + userId;

			// Set other properties
			litName.Text = fullname;
			litTitle.Text = title;

			// Set the profile image
			string profilePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["profilePhotoFolder"].ToString();
			string photoFilename = "https://www.stability.org/V1/Images/icons8-customer-64.png"; // Default image
			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
			var profileImage = (from ph in dc.ProfilePhotos
								join p in dc.Photos on ph.PhotoId equals p.PhotoId
								where ph.UserId == userId && ph.IsCurrrent == true
								orderby p.CreatedOn descending
								select new { p.FilenameCropped }).Take(1).SingleOrDefault();

			if (profileImage != null)
			{
				photoFilename = "https://www.stability.org/" + profilePhotoFolder + profileImage.FilenameCropped;
			}
			imgTeamMember.ImageUrl = photoFilename;

			// Build roles text with spans
			string rolesText = string.Empty;
			if (isOwner)
			{
				rolesText += "<span class='role'>Team Lead</span> | ";
				hypMasonryItem.CssClass += " team-owner"; // Always apply Team Owner class first
			}
			else
			{
				var userRoles = (from uo in dc.UserOrganizations
								 where uo.UserId == userId && uo.OrganizationId == new Guid(organizationId)
								 select new
								 {
									 uo.IsTeamAdministrator,
									 uo.IsVolunteerCoordinator
								 }).Take(1).SingleOrDefault();

				if (userRoles != null)
				{
					if (userRoles.IsVolunteerCoordinator)
					{
						rolesText += "<span class='role'>Volunteer Coordinator</span> | ";
						hypMasonryItem.CssClass += " volunteer-coordinator";
					}
					if (userRoles.IsTeamAdministrator)
					{
						rolesText += "<span class='role'>Team Admin</span> | ";
						if (!userRoles.IsVolunteerCoordinator)
						{
							hypMasonryItem.CssClass += " team-administrator";
						}
					}
				}
			}
			litRoles.Text = rolesText.TrimEnd(" | ".ToCharArray()); // Remove trailing separator
		}
	}
	protected void rptGalleryGrid_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
	{
		string causePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["causePhotoFolder"].ToString();
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			RepeaterItem dataItem = (RepeaterItem)e.Item;
			Literal litGalleryGridCategory = (Literal)e.Item.FindControl("litGalleryGridCategory");
			Image imgGalleryImage = (Image)e.Item.FindControl("imgGalleryImage");
			HyperLink hypGalleryModal = (HyperLink)e.Item.FindControl("hypGalleryModal");

			string campaignName = (string)DataBinder.Eval(dataItem.DataItem, "campaignName");
			string filename = (string)DataBinder.Eval(dataItem.DataItem, "filename");
			litGalleryGridCategory.Text = "<div class=\"single-gallery " + campaignName.Replace(" ", "") + "\">";
			imgGalleryImage.ImageUrl = "https://www.stability.org" + causePhotoFolder + filename;

			hypGalleryModal.NavigateUrl = causePhotoFolder + filename;
			hypGalleryModal.Text = "<span><i class=\"fa fa-eye\"></i></span>";
		}
	}
	protected void rptGalleryMenu_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			RepeaterItem dataItem = (RepeaterItem)e.Item;
			HyperLink hypGalleryMenu = (HyperLink)e.Item.FindControl("hypGalleryMenu");
			Literal litIdControl = (Literal)e.Item.FindControl("litIdControl");
			string URLFriendlyCampaignName = (string)DataBinder.Eval(dataItem.DataItem, "URLFriendlyCampaignName");
			string deploymentName = (string)DataBinder.Eval(dataItem.DataItem, "deploymentName");
			litIdControl.Text = "<li data-filter=\"." + URLFriendlyCampaignName + "\" runat=\"server\" id=\"liControl\">";
			hypGalleryMenu.Text = deploymentName;
		}
	}
	protected void rptTicker_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			RepeaterItem dataItem = (RepeaterItem)e.Item;
			HyperLink hypOrganizationName = (HyperLink)e.Item.FindControl("hypOrganizationName");
			string organizationName = (string)DataBinder.Eval(dataItem.DataItem, "Name");
			string proxyWebsiteURL = (string)DataBinder.Eval(dataItem.DataItem, "ProxyWebsiteURL"); 
			string urlFriendlyName = (string)DataBinder.Eval(dataItem.DataItem, "URLFriendlyName");
			Guid organizationId = (Guid)DataBinder.Eval(dataItem.DataItem, "OrganizationId");
			hypOrganizationName.Text = organizationName;
			hypOrganizationName.NavigateUrl = proxyWebsiteURL;
			if (String.IsNullOrEmpty(proxyWebsiteURL))
			{
				hypOrganizationName.NavigateUrl = "https://www.stability.org/w/" + urlFriendlyName;
			}
		}
	}
	protected void rptPrograms_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			RepeaterItem dataItem = (RepeaterItem)e.Item;
			Literal litProgramName = (Literal)e.Item.FindControl("litProgramName");
			Literal litProgramDescription = (Literal)e.Item.FindControl("litProgramDescription");

			Literal litRemote = (Literal)e.Item.FindControl("litRemote");
			Literal litTraining = (Literal)e.Item.FindControl("litTraining");
			Literal litDeployment = (Literal)e.Item.FindControl("litDeployment");

			string campaignName = (string)DataBinder.Eval(dataItem.DataItem, "Name");
			string missionPurpose = (string)DataBinder.Eval(dataItem.DataItem, "Description");
			bool isRemoteOnly = (bool)DataBinder.Eval(dataItem.DataItem, "IsRemoteOnly");
			bool isDeploymentRequired = (bool)DataBinder.Eval(dataItem.DataItem, "IsDeploymentRequired");
			bool isTrainingRequired = (bool)DataBinder.Eval(dataItem.DataItem, "IsTrainingRequired");
			litProgramDescription.Text = missionPurpose;
			litProgramName.Text = campaignName;

			litRemote.Text = isRemoteOnly ? "Remote Allowed" : "No Remote Allowed";
			litTraining.Text = isTrainingRequired ? "Training Required" : "No Pre-training Needed";
			litDeployment.Text = isDeploymentRequired ? "Deployment Required" : "Optional Deployment";
		}
	}
	protected void rptVolunteerOpportunities_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			RepeaterItem dataItem = (RepeaterItem)e.Item;
			Literal litVolunteerOpportunityName = (Literal)e.Item.FindControl("litVolunteerOpportunityName");
			Literal litVolunteerOpportunityDescription = (Literal)e.Item.FindControl("litVolunteerOpportunityDescription");
			Literal litEventName = (Literal)e.Item.FindControl("litEventName"); 
			Image imgSlider = (Image)e.Item.FindControl("imgSlider");
			HyperLink hypVolunteer = (HyperLink)e.Item.FindControl("hypVolunteer");
			HyperLink hypDonate = (HyperLink)e.Item.FindControl("hypDonate");

			Guid organizationEventId = (Guid)DataBinder.Eval(dataItem.DataItem, "OrganizationEventId");
			string deploymentName = (string)DataBinder.Eval(dataItem.DataItem, "deploymentName");
			string missionPurpose = (string)DataBinder.Eval(dataItem.DataItem, "MissionPurpose");
			string volunteerURL = (string)DataBinder.Eval(dataItem.DataItem, "VolunteerURL");

			string disasterName = (string)DataBinder.Eval(dataItem.DataItem, "DisasterName");
			string disasterDescription = (string)DataBinder.Eval(dataItem.DataItem, "DisasterDescription");
			DateTime disasterDate = (DateTime)DataBinder.Eval(dataItem.DataItem, "DisasterDate");
			Guid organizationId = (Guid)DataBinder.Eval(dataItem.DataItem, "organizationId");
			string eventTypeName = (string)DataBinder.Eval(dataItem.DataItem, "EventTypeName");
			string DonationURL = (string)DataBinder.Eval(dataItem.DataItem, "DonationURL");
			string urlFriendlyDisasterName = (string)DataBinder.Eval(dataItem.DataItem, "urlFriendlyDisasterName");

			litVolunteerOpportunityDescription.Text = missionPurpose;
			litVolunteerOpportunityName.Text = deploymentName;
			litEventName.Text = disasterName;
			hypVolunteer.NavigateUrl = "https://www.stability.org/V1/NonProfit/DeploymentTeams.aspx?organizationId=" + organizationId;

			if (!String.IsNullOrEmpty(DonationURL))
			{

				hypDonate.NavigateUrl = DonationURL;
				hypDonate.Text = "Donate";
				hypDonate.Attributes["class"] = "btn-donate";
			}
			else
			{
				if (!String.IsNullOrEmpty(organizationDonationLink))
				{
					hypDonate.NavigateUrl = organizationDonationLink;
					hypDonate.Text = "Donate";
					hypDonate.Attributes["class"] = "btn-donate";
				}
				else
				{
					hypDonate.Visible = false;
				}
			}

			if (!String.IsNullOrEmpty(volunteerURL))
			{
				hypVolunteer.NavigateUrl = volunteerURL;
				hypVolunteer.Visible = true;
			}

			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

			var organizationEventPhoto = (from oep in dc.OrganizationEventPhotos
										  join p in dc.Photos on oep.PhotoId equals p.PhotoId
										  where oep.OrganizationEventId == organizationEventId
										  orderby p.CreatedOn descending
										  select new { p.Filename }).Take(1).SingleOrDefault();

			if (organizationEventPhoto != null)
			{
				imgSlider.ImageUrl = "https://www.stability.org" + causePhotoFolder + organizationEventPhoto.Filename;
			}
			else
			{
				imgSlider.ImageUrl = "https://www.stability.org" + causePhotoFolder + "stabilityevent.png";
			}

		}
	}
	protected void rptDisasters_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			RepeaterItem dataItem = (RepeaterItem)e.Item;
			Literal litDisasterName = (Literal)e.Item.FindControl("litDisasterName");
			Literal litDisasterDate = (Literal)e.Item.FindControl("litDisasterDate");
			Literal litDisasterDescription = (Literal)e.Item.FindControl("litDisasterDescription");
			Literal litDeploymentName = (Literal)e.Item.FindControl("litDeploymentName"); 
			Image imgDisasterType = (Image)e.Item.FindControl("imgDisasterType");
			HyperLink hypVolunteer = (HyperLink)e.Item.FindControl("hypVolunteer");

			HtmlAnchor linkDonate = (HtmlAnchor)e.Item.FindControl("linkDonate");

			Guid organizationEventId = (Guid)DataBinder.Eval(dataItem.DataItem, "OrganizationEventId");

			string disasterName = (string)DataBinder.Eval(dataItem.DataItem, "DisasterName");
			string disasterDescription = (string)DataBinder.Eval(dataItem.DataItem, "DisasterDescription");
			DateTime disasterDate = (DateTime)DataBinder.Eval(dataItem.DataItem, "DisasterDate");
			string deploymentName = (string)DataBinder.Eval(dataItem.DataItem, "deploymentName");
			Guid organizationId = (Guid)DataBinder.Eval(dataItem.DataItem, "organizationId");
			string eventTypeName = (string)DataBinder.Eval(dataItem.DataItem, "EventTypeName");
			string DonationURL = (string)DataBinder.Eval(dataItem.DataItem, "DonationURL");
			string URLFriendlyCampaignName = (string)DataBinder.Eval(dataItem.DataItem, "URLFriendlyCampaignName");


			hypVolunteer.NavigateUrl = "https://www.stability.org/V1/NonProfit/DeploymentTeams.aspx?organizationId=" + organizationId;


			if (!String.IsNullOrEmpty(DonationURL))
			{

				linkDonate.HRef = DonationURL;
				linkDonate.InnerText = "Donate";
				linkDonate.Attributes["class"] = "btn-donate";
			}
			else
			{
				if(!String.IsNullOrEmpty(organizationDonationLink))
				{
					linkDonate.HRef = organizationDonationLink;
					linkDonate.InnerText = "Donate";
					linkDonate.Attributes["class"] = "btn-donate";
				}
				else
				{
					linkDonate.Visible = false;
				}
			}

			imgDisasterType.ImageUrl = "https://www.stability.org/site/aid/images/disastercolor.png";
			if (!String.IsNullOrEmpty(eventTypeName) &&
				(eventTypeName.Equals("flood", StringComparison.OrdinalIgnoreCase) ||
				 eventTypeName.Equals("wildfire", StringComparison.OrdinalIgnoreCase) ||
				 eventTypeName.Equals("tornado", StringComparison.OrdinalIgnoreCase) ||
				 eventTypeName.Equals("hurricane", StringComparison.OrdinalIgnoreCase)))
				{
					imgDisasterType.ImageUrl = "https://www.stability.org/site/images/icons/" + eventTypeName + ".png";
				}
			litDisasterName.Text = disasterName;
			litDisasterDate.Text = disasterDate.ToLongDateString();
			litDisasterDescription.Text = disasterDescription;
			litDeploymentName.Text = deploymentName;
		}
	}

	protected void rptCauseSlider_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			RepeaterItem dataItem = (RepeaterItem)e.Item;
			Literal litCauseName = (Literal)e.Item.FindControl("litCauseName");
			Literal litCauseDescription = (Literal)e.Item.FindControl("litCauseDescription");
			Image imgSlider = (Image)e.Item.FindControl("imgSlider");
			HyperLink hypVolunteer = (HyperLink)e.Item.FindControl("hypVolunteer");
			HyperLink hypDonate = (HyperLink)e.Item.FindControl("hypDonate");

			Guid organizationEventId = (Guid)DataBinder.Eval(dataItem.DataItem, "OrganizationEventId");
			string deploymentName = (string)DataBinder.Eval(dataItem.DataItem, "deploymentName");
			string missionPurpose = (string)DataBinder.Eval(dataItem.DataItem, "MissionPurpose");
			string volunteerURL = (string)DataBinder.Eval(dataItem.DataItem, "VolunteerURL");
			string deploymentDonationURL = (string)DataBinder.Eval(dataItem.DataItem, "DonationURL");
			string URLFriendlyCampaignName = (string)DataBinder.Eval(dataItem.DataItem, "URLFriendlyCampaignName");
			litCauseDescription.Text = missionPurpose;
			litCauseName.Text = deploymentName;

			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

			var organizationEventPhoto = (from oep in dc.OrganizationEventPhotos
										  join p in dc.Photos on oep.PhotoId equals p.PhotoId
										  where oep.OrganizationEventId == organizationEventId
										  orderby p.CreatedOn descending
										  select new { p.Filename }).Take(1).SingleOrDefault();

			if (organizationEventPhoto != null)
			{
				imgSlider.ImageUrl = "https://www.stability.org" + causePhotoFolder + organizationEventPhoto.Filename;
			}

			hypVolunteer.NavigateUrl = "https://www.stability.org/V1/NonProfit/DeploymentTeams.aspx?organizationId=" + organizationId;

			if (!String.IsNullOrEmpty(deploymentDonationURL))
			{
				hypDonate.Visible = true;
				hypDonate.NavigateUrl = deploymentDonationURL;
			}
			else
			{
				if (!String.IsNullOrEmpty(organizationDonationLink))
				{
					hypDonate.Visible = true;
					hypDonate.NavigateUrl = organizationDonationLink;
				}
				else
				{
					hypDonate.Visible = false;
				}
			}
		}
	}

	[WebMethod]
	public static string GetAffiliatedCountyList(Guid organizationId)
	{
		// Disable caching for the response
		HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		HttpContext.Current.Response.Cache.SetNoStore();

		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

		// Get child organizations and include the parent organization
		var childOrganizations = dc.Organizations
			.Where(o => o.ParentOrganizationId == organizationId || o.OrganizationId == organizationId)
			.Select(o => o.OrganizationId)
			.ToList();

		// Ensure the parent organization is included even if it references itself
		if (!childOrganizations.Contains(organizationId))
		{
			childOrganizations.Add(organizationId);
		}

		// Query counties for the relevant organizations (parent + children)
		var counties = from ol in dc.OrganizationLocations
					   join c in dc.Counties on ol.CountyId equals c.CountyId
					   join s in dc.USStates on c.StateId equals s.StatesId
					   join o in dc.Organizations on ol.OrganizationId equals o.OrganizationId
					   where childOrganizations.Contains(ol.OrganizationId) && ol.IsActive
					   select new
					   {
						   CountyName = c.Name,
						   StateName = s.Name,
						   OrganizationName = o.Name,
						   o.URLFriendlyName,
						   o.OrganizationId
					   };

		// Assign colors to organizations
		var orgColorMap = AssignColorsToOrgs(counties.Select(c => c.OrganizationId));

		// Group results by state
		var grouped = counties
			.GroupBy(x => x.StateName)
			.Select(g => new
			{
				StateName = g.Key,
				Counties = g.Select(x => new
				{
					x.CountyName,
					x.OrganizationName,
					x.URLFriendlyName,
					Color = orgColorMap[x.OrganizationId]
				}).ToList()
			}).ToList();

		// Return the results as JSON
		return JsonConvert.SerializeObject(grouped);
	}

	public class RgbColor
	{
		public int R;
		public int G;
		public int B;

		public RgbColor(int r, int g, int b)
		{
			R = r;
			G = g;
			B = b;
		}

		public string ToHex()
		{
			return string.Format("#{0:X2}{1:X2}{2:X2}", R, G, B);
		}
	}

	private static Dictionary<Guid, string> AssignColorsToOrgs(IEnumerable<Guid> organizationIds)
	{
		var uniqueIds = organizationIds.Distinct().ToList();
		var palette = ColorUtils.GenerateColorPalette(uniqueIds.Count);

		var colorMap = new Dictionary<Guid, string>();
		for (int i = 0; i < uniqueIds.Count; i++)
		{
			colorMap[uniqueIds[i]] = palette[i];
		}

		return colorMap;
	}

	public static class ColorUtils
	{
		public static List<string> GenerateColorPalette(int count)
		{
			var colors = new List<string>();
			double goldenRatioConjugate = 0.618033988749895;
			double h = 0;

			for (int i = 0; i < count; i++)
			{
				h += goldenRatioConjugate;
				h %= 1;

				var rgb = HslToRgb(h, 0.5, 0.6);
				colors.Add(rgb.ToHex());
			}

			return colors;
		}

		public static RgbColor HslToRgb(double h, double s, double l)
		{
			double r, g, b;

			if (s == 0)
			{
				r = g = b = l;
			}
			else
			{
				double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
				double p = 2 * l - q;
				r = Hue2Rgb(p, q, h + 1.0 / 3.0);
				g = Hue2Rgb(p, q, h);
				b = Hue2Rgb(p, q, h - 1.0 / 3.0);
			}

			return new RgbColor((int)(r * 255), (int)(g * 255), (int)(b * 255));
		}

		private static double Hue2Rgb(double p, double q, double t)
		{
			if (t < 0) t += 1;
			if (t > 1) t -= 1;
			if (t < 1.0 / 6.0) return p + (q - p) * 6 * t;
			if (t < 1.0 / 2.0) return q;
			if (t < 2.0 / 3.0) return p + (q - p) * (2.0 / 3.0 - t) * 6;
			return p;
		}
	}
}