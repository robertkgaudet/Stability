using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class V1_NonProfit_TeamRole : BaseWebForm
{
	public string positionId;
	public string organizationId;
	public int linkDetailCounter = 0;
	public string videoId;
	public string positionName;
	public string programId = string.Empty;
	public string programName = string.Empty;
	public string teamName = string.Empty;
	public string signedInUserFullName = string.Empty;
	public string urlFriendlyName = string.Empty;

	protected void Page_Load(object sender, EventArgs e)
	{
		organizationId		= Request.QueryString["organizationId"];
		positionId			= Request.QueryString["positionId"];
		programId			= Request.QueryString["programId"];
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

		TeamRoles teamRoles = TeamRoleService.GetTeamRoles(userId, new Guid(organizationId), false);

		if (!String.IsNullOrEmpty(programId))
		{
			hypProgramRoles.Text = "Back to Program";
			hypProgramRoles.NavigateUrl = "/V1/NonProfit/Program.aspx?programId=" + programId + "&organizationId=" + organizationId;

			Guid parsedProgramId = new Guid(programId); // Convert programId to Guid

			// Join and filter on ProgramId
			var positions = from p in dc.Positions
							join pp in dc.ProgramPositions on p.PositionId equals pp.PositionId
							where pp.ProgramId == parsedProgramId
							select new { p.Name, p.PositionId, pp.ProgramId, p.DeploymentStatus, p.VideoTrainingURL, p.CheckListText };

			dlPositions.DataSource = positions;
			dlPositions.DataBind();
		}
		else
		{
			hypProgramRoles.Text = "Back to Programs";
			hypProgramRoles.NavigateUrl = "/V1/NonProfit/Programs.aspx?organizationId=" + organizationId;
			var positions = from p in dc.Positions
							where p.OrganizationId == new Guid(organizationId)
							&& p.IsDeleted == false
							orderby p.Name
							select new { p.Name, p.PositionId, ProgramId = (Guid?)null, p.DeploymentStatus, p.VideoTrainingURL, p.CheckListText };

			dlPositions.DataSource = positions;
			dlPositions.DataBind();
		}

		if(!String.IsNullOrEmpty(programId))
		{
			programName = (from p in dc.Programs
						   where p.ProgramId == new Guid(programId)
						   select p.Name).SingleOrDefault();
			
			lblProgramName.Text = programName + " Program Roles";
		}

		if (User.IsInRole("Administrator") || teamRoles.IsTeamOwner || teamRoles.IsTeamAdministrator)
		{
			divEditAdd.Visible = true;
			var signedInUserName = (from p in dc.Profiles
									where p.UserId == userId
									select new { p.Firstname, p.Lastname }).SingleOrDefault();

			signedInUserFullName = signedInUserName.Firstname + " " + signedInUserName.Lastname;
		}

		var organization = (from o in dc.Organizations
						   where o.OrganizationId == new Guid(organizationId)
						   select o).SingleOrDefault();

		teamName = organization.Name;
		urlFriendlyName = organization.URLFriendlyName;
		hypLogo.NavigateUrl = "/V1/NonProfit/Default.aspx?organizationId=" + organizationId;
		if (!String.IsNullOrEmpty(organization.Logo))
		{
			imgLogo.Visible = true;
			imgLogo.ImageUrl = "/site/Images/Logos/" + organization.Logo;
			imgLogo.AlternateText = organization.Name + " Logo";
		}
		else
		{
			//Use placeholder image.imgLogo.Visible = true;
			imgLogo.ImageUrl = "/V1/Images/Logo-Placeholder.png";
			imgLogo.AlternateText = organization.Name + " Logo";
		}
		imgLogo.ImageUrl = "/site/Images/Logos/" + organization.Logo;

		LoadPositionDetails(positionId);
		LoadProgramsForPosition(positionId);
		LoadEventData(positionId);
		LoadVolunteerOpenings(positionId);
	}

	private void LoadVolunteerOpenings(string positionId)
	{
		//Get the AVAILABLE POSITIONS
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		// Fetch the positions
		var positions = (from po in dc.Positions
						join oep in dc.OpenPositions on po.PositionId equals oep.PositionId
						join oe in dc.OrganizationEvents on oep.OrganizationEventId equals oe.OrganizationEventId
						where po.PositionId == new Guid(positionId)
						&& oep.IsDeleted == false
						&& oep.DeploymentDate >= DateTime.Today // Exclude past deployment dates
						 select new
						{
							po.Description,
							po.PositionId,
							po.IsRemote,
							po.Name,
							po.RequiresCertification,
							po.RequiresDeployment,
							po.RequiresTraining,
							oep.ArrivalTime,
							oep.DepartureTime,
							oep.HasDate,
							oep.NumberNeeded,
							oe.OrganizationEventId,
							oep.OrganizationEventPositionId,
							oep.DeploymentDate,
							oep.VolunteerHourlyRate
						}).ToList().OrderBy(o => o.DeploymentDate);

		rptPositions.DataSource = positions;
		rptPositions.DataBind();
	}

	protected void rptPositions_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		//Get the positions for each date.
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{

			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
			RepeaterItem dataItem = (RepeaterItem)e.Item;
			Guid organizationEventId = (Guid)DataBinder.Eval(dataItem.DataItem, "OrganizationEventId");
			Guid positionId = (Guid)DataBinder.Eval(dataItem.DataItem, "PositionId");
			Guid organizationEventPositionId = (Guid)DataBinder.Eval(dataItem.DataItem, "OrganizationEventPositionId");
			String position = (string)DataBinder.Eval(dataItem.DataItem, "Name");
			String description = (string)DataBinder.Eval(dataItem.DataItem, "Description");
			bool isRemote = (bool)DataBinder.Eval(dataItem.DataItem, "IsRemote");
			int numberNeeded = (int)DataBinder.Eval(dataItem.DataItem, "NumberNeeded");
			decimal? volunteerHourlyRate = DataBinder.Eval(dataItem.DataItem, "VolunteerHourlyRate") as decimal?;

			bool alreadyInPosition = false;

			bool isUserIdOwner = IsUserIdOwner(organizationId, userId.ToString());
			bool isUserTeamAdministrator = IsUserTeamAdministrator(organizationId, userId.ToString());

			TimeSpan arrivalTime = TimeSpan.Zero;
			if (DataBinder.Eval(dataItem.DataItem, "ArrivalTime") != null)
			{
				arrivalTime = (TimeSpan)DataBinder.Eval(dataItem.DataItem, "ArrivalTime");
			}

			TimeSpan departureTime = TimeSpan.Zero;
			if (DataBinder.Eval(dataItem.DataItem, "DepartureTime") != null)
			{
				departureTime = (TimeSpan)DataBinder.Eval(dataItem.DataItem, "DepartureTime");
			}

			bool hasDate = (bool)DataBinder.Eval(dataItem.DataItem, "HasDate");

			Label lblPosition = (Label)e.Item.FindControl("lblPosition");
			Label lblTime = (Label)e.Item.FindControl("lblTime");
			Literal litRemainingPositions = (Literal)e.Item.FindControl("litRemainingPositions");
			Label litDate = (Label)e.Item.FindControl("litDate"); 
			//Literal litPostionDetails = (Literal)e.Item.FindControl("litPostionDetails");
			Literal litParticipants = (Literal)e.Item.FindControl("litParticipants");
			Button btnSignUp = (Button)e.Item.FindControl("btnSignUp");
			Button btnDeleteSpot = (Button)e.Item.FindControl("btnDeleteSpot");
			HyperLink hypSignIn = (HyperLink)e.Item.FindControl("hypSignIn");

			DateTime deploymentDate = DateTime.MinValue;
			if (DataBinder.Eval(dataItem.DataItem, "DeploymentDate") != null)
			{
				deploymentDate = (DateTime)DataBinder.Eval(dataItem.DataItem, "DeploymentDate");
			}
			litDate.Text = deploymentDate.ToLongDateString();


			//Check for signups and count.
			var ClaimedPositions = (from uoep in dc.ClaimedPositions
									join p in dc.Profiles on uoep.UserId equals p.UserId
												  join u in dc.aspnet_Memberships on p.UserId equals u.UserId
												  where uoep.OrganizationEventPositionId == organizationEventPositionId
												  select new { uoep, p, u.Email }).Distinct().OrderBy(o => o.uoep.CreatedOn).ToList();

			int userSelectedPositionCount = numberNeeded - ClaimedPositions.Count();
			string participants = string.Empty;
			foreach (var ClaimedPosition in ClaimedPositions)
			{
				Guid thisUserId = ClaimedPosition.p.UserId;

				if (thisUserId == userId)
				{
					alreadyInPosition = true;
				}

				//Set this user info to this position and date.
				char firstName = ClaimedPosition.p.Firstname[0];
				char lastName = ClaimedPosition.p.Lastname[0];
				string email = ClaimedPosition.Email;
				//onclick=\"window.location.href='/V1/Member/Default.aspx?userid=" + thisUserId + "'\"
				if (User.IsInRole("administrator") || isUserIdOwner || isUserTeamAdministrator)
				{
					participants += "<span onclick=\"return btnClick(this);\" data-toggle=\"modal\" data-target=\"#messageMemberModal\" data-email=\"" + email + "\" data-name=\"" + ClaimedPosition.p.Firstname + " " + ClaimedPosition.p.Lastname + "\" class=\"circle\" data-placement=\"top\" title=\"" + ClaimedPosition.p.Firstname + " " + ClaimedPosition.p.Lastname + "\">" + firstName + lastName + "</span>";
				}
				else
				{
					participants += "<span onclick=\"window.location.href='/V1/Member/Default.aspx?userid=" + thisUserId + "'\" class=\"circle\" data-toggle=\"tooltip\" data-placement=\"top\" title=\"" + ClaimedPosition.p.Firstname + " " + ClaimedPosition.p.Lastname + "\">" + firstName + lastName + "</span>";
				}
			}

			litParticipants.Text = participants;
			litRemainingPositions.Text = userSelectedPositionCount + "/" + numberNeeded.ToString() + " remaining";





			//--------- BEGIN GET THE TIME INFO --------------
			DateTime arrivalDateTime = DateTime.MinValue;
			DateTime dpeartDateTime = DateTime.MinValue;
			if (arrivalTime != TimeSpan.Zero)
			{
				arrivalDateTime = DateTime.Today.Add(arrivalTime);
			}
			if (arrivalTime != TimeSpan.Zero)
			{
				dpeartDateTime = DateTime.Today.Add(departureTime);
			}

			// Format to 12-hour clock with AM/PM
			string formattedArrivalTime = arrivalDateTime != DateTime.MinValue ? arrivalDateTime.ToString("h:mmtt") : string.Empty;
			string formattedDepartureTime = dpeartDateTime != DateTime.MinValue ? dpeartDateTime.ToString("h:mmtt") : string.Empty;
			string time = string.Empty;
			if (formattedArrivalTime != string.Empty && formattedDepartureTime != string.Empty)
			{
				time = formattedArrivalTime + " to " + formattedDepartureTime;
			}
			else if
			(!String.IsNullOrEmpty(formattedArrivalTime))
			{
				time = "Arrive at " + formattedArrivalTime;
			}
			else
			{
				time = "Arrive anytime";
			}

			lblTime.Text = time;
			//--------- END GET THE TIME INFO --------------

			string details = description;
			//litPostionDetails.Text = (isRemote ? "Remote: YES - This can be a remote position." : "Remote: NO - Requires on site work.") + "<Br>Description: " + details;
			if (User.IsInRole("administrator") || isUserIdOwner || isUserTeamAdministrator)
			{
				// Format the rate if it has a value, otherwise use "N/A"
				string rateText = volunteerHourlyRate.HasValue
				? string.Format(" (${0:0.00}) <span class='small'>*rate visible to admins only</span>", volunteerHourlyRate.Value)
				: " (Rate N/A) <span class='small'>*rate visible to admins only</span>";

				// Append the rate text to the position name
				position += rateText;
			}
			lblPosition.Text = position;
			if (userSelectedPositionCount == 0)
			{
				//No more open positions
				btnSignUp.Text = "No Open Spots";
				btnSignUp.Enabled = false;
				btnSignUp.CssClass = "btn w-xs btn-default";

				if (User.Identity.IsAuthenticated)
				{
					//Delete feature.
					if (User.IsInRole("administrator") || isUserIdOwner || isUserTeamAdministrator)
					{
						btnDeleteSpot.CssClass = "btn btn-danger delete-btn";
						btnDeleteSpot.Text = "Delete Spot";
						btnDeleteSpot.Visible = true;
						btnDeleteSpot.Attributes.Add("data-value", organizationEventPositionId.ToString());
					}
				}
			}
			else
			{
				if (User.Identity.IsAuthenticated)
				{
					//Delete feature.
					if (User.IsInRole("administrator") || isUserIdOwner || isUserTeamAdministrator)
					{
						btnDeleteSpot.CssClass = "btn btn-danger delete-btn";
						btnDeleteSpot.Text = "Delete Spot";
						btnDeleteSpot.Visible = true;
						btnDeleteSpot.Attributes.Add("data-value", organizationEventPositionId.ToString());
					}

					if (alreadyInPosition)
					{
						//User is already in this position or another position, change button.
						//User is eligiable to choose here.
						btnSignUp.CssClass = "btn btn-default";
						btnSignUp.Text = "Spot Claimed";
						btnSignUp.Enabled = false;
					}
					else
					{
						//User is eligiable to choose here.
						btnSignUp.CssClass = "btn btn-success insert-btn";
						btnSignUp.Text = "Claim Spot";
						btnSignUp.Attributes.Add("data-value", organizationEventPositionId.ToString());
						btnSignUp.Attributes.Add("data-organization-event-id", organizationEventId.ToString());
					}
				}
				else
				{
					//Send to registration / sign up page
					btnSignUp.Visible = false;
					hypSignIn.Visible = true;
					hypSignIn.CssClass = "btn btn-info";
					hypSignIn.Text = "Claim Spot";
					string returnURL = "/V1/NonProfit/TeamRole.aspx?organizationId=" + organizationId + "&positionId=" + positionId;
					hypSignIn.NavigateUrl = "/V1/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(returnURL);
				}
			}
		}
	}

	[WebMethod]
	public static string DeleteUserOrganizationEventPosition(string organizationEventPositionId)
	{
		// Using LINQ to SQL to insert the record
		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
		{
			//Get all of the users in the position and delete the records.
			var userOrganizationEventPositions = from oep in dc.ClaimedPositions
												 where oep.OrganizationEventPositionId == new Guid(organizationEventPositionId)
												 select oep;

			foreach (var oep in userOrganizationEventPositions)
			{
				oep.IsActive = false;
			}

			// Submit changes to apply the updates to the database
			dc.SubmitChanges();

			var openPositions = (from oep in dc.OpenPositions
											 where oep.OrganizationEventPositionId == new Guid(organizationEventPositionId)
											 select oep).SingleOrDefault();

			// Submit the changes to the database
			openPositions.IsDeleted = true;
			dc.SubmitChanges();
		}

		return "Spot has been deleted.";
	}

	[WebMethod]
	public static string InsertUserOrganizationEventPosition(string organizationEventPositionId, string organizationEventId, string userId, string organizationId)
	{
		// Generate a new GUID for UserOrganizationEventPositionId
		Guid userOrganizationEventPositionId = Guid.NewGuid();

		// Get the current user ID (this is just an example; adapt as needed)
		//string userId = "example-user-id"; // Replace with your actual method to get the user ID

		// Get the current date and time
		DateTime createdOn = DateTime.Now;

		// Default value for IsActive
		bool isActive = true;

		// Using LINQ to SQL to insert the record
		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
		{
			ClaimedPosition newRecord = new ClaimedPosition
			{
				OrganizationId = new Guid(organizationId),
				OrganizationEventId = new Guid(organizationEventId),
				UserOrganizationEventPositionId = userOrganizationEventPositionId,
				OrganizationEventPositionDateId = null, // Set to null
				OrganizationEventPositionId = new Guid(organizationEventPositionId),
				UserId = new Guid(userId),
				CreatedOn = createdOn,
				IsActive = isActive
			};

			// Insert the new record
			dc.ClaimedPositions.InsertOnSubmit(newRecord);

			// Submit the changes to the database
			dc.SubmitChanges();
		}

		return "Your spot has been reserved, select Get Trained to prepare for your position.";
	}
	private void LoadEventData(string positionId)
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		// Query to join tables and fetch the required data
		//var eventData = from uoep in dc.UserOrganizationEventPositions
		//					join oep in dc.OpenPositions on uoep.OrganizationEventPositionId equals oep.OrganizationEventPositionId
		//					join oe in dc.OrganizationEvents on oep.OrganizationEventId equals oe.OrganizationEventId
		//					join e in dc.Events on oe.EventId equals e.EventId
		//					join profile in dc.Profiles on uoep.UserId equals profile.UserId
		//					where oep.PositionId == new Guid(positionId)
		//					group new { uoep, oep, e, profile } by new { e.Name, oep.DeploymentDate } into groupedData
		//					select new
		//					{
		//						EventName = groupedData.Key.Name,
		//						DeploymentDate = groupedData.Key.DeploymentDate,
		//						Users = groupedData.Select(g => new { g.profile.Firstname, g.profile.Lastname }).ToList()
		//					};

		var eventData = (from uoep in dc.ClaimedPositions
						 join oep in dc.OpenPositions on uoep.OrganizationEventPositionId equals oep.OrganizationEventPositionId
						 join oe in dc.OrganizationEvents on oep.OrganizationEventId equals oe.OrganizationEventId
						 join e in dc.Events on oe.EventId equals e.EventId
						 join profile in dc.Profiles on uoep.UserId equals profile.UserId
						 where oep.PositionId == new Guid(positionId)
						 group new { uoep, oep, oe, e, profile } by new { e.Name, oe.OrganizationEventId, oep.DeploymentDate } into groupedData
						 orderby groupedData.Key.DeploymentDate descending
						 select new
						 {
							 EventName = groupedData.Key.Name,
							 OrganizationEventId = groupedData.Key.OrganizationEventId,
							 DeploymentDate = groupedData.Key.DeploymentDate, // Leave as DateTime
							 Users = groupedData.Select(g => new { g.profile.Firstname, g.profile.Lastname, g.profile.UserId }).ToList()
						 }).ToList();

		var formattedEventData = eventData.Select(ed => new
		{
			ed.EventName,
			ed.OrganizationEventId,
			// Format DeploymentDate after data retrieval
			DeploymentDate = ed.DeploymentDate.HasValue ? ed.DeploymentDate.Value.ToString("D") : string.Empty,
			ed.Users
		}).ToList();

		// Bind the result to the Repeater
		rptEvent.DataSource = formattedEventData.ToList();
		rptEvent.DataBind();


		var userCountData = (from uoep in dc.ClaimedPositions
							 join oep in dc.OpenPositions on uoep.OrganizationEventPositionId equals oep.OrganizationEventPositionId
							 join oe in dc.OrganizationEvents on oep.OrganizationEventId equals oe.OrganizationEventId
							 join e in dc.Events on oe.EventId equals e.EventId
							 join profile in dc.Profiles on uoep.UserId equals profile.UserId
							 where oep.PositionId == new Guid(positionId) // Filter by the specific PositionId
							 group new { uoep, profile } by new { uoep.UserId, profile.Firstname, profile.Lastname } into groupedData
							 select new
							 {
								 UserId = groupedData.Key.UserId,
								 Firstname = groupedData.Key.Firstname,
								 Lastname = groupedData.Key.Lastname,
								 Count = groupedData.Count() // Count occurrences
							 }).OrderByDescending(x => x.Count).ToList();

		UserCountRepeater.DataSource = userCountData.ToList();
		UserCountRepeater.DataBind();
	}

	private void LoadProgramsForPosition(string positionId)
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		// Query to fetch programs associated with the specified positionID
		var associatedPrograms = from pp in dc.ProgramPositions
									 join p in dc.Programs on pp.ProgramId equals p.ProgramId
									 where pp.PositionId == new Guid(positionId)
									 select new
									 {
										 ProgramName = p.Name,
										 ProgramDescription = p.Description // Adjust field names as per your schema
									 };

		// Binding the result to the Repeater
		ProgramRepeater.DataSource = associatedPrograms.ToList();
		ProgramRepeater.DataBind();
	}
	protected void LoadPositionDetails(string positionId)
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var position = (from p in dc.Positions
					   where p.PositionId == new Guid(positionId)
					   select p).SingleOrDefault();

		//Total count of items and total cost.
		positionName = position.Name;
		string description = position.Description;
		int? deploymentStatus = position.DeploymentStatus;
		bool requiresTraining = position.RequiresTraining;
		bool requiresCertification = position.RequiresCertification;
		bool sharedPosition = false;
		if (position.IsShared != null)
		{ 
			sharedPosition = (bool)position.IsShared;
		}
		string trainingText = position.TrainingText;
		string videoTrainingURL = position.VideoTrainingURL;
		string positionSummary = position.PositionSummary;
		string trainingCheclist = position.CheckListText;

		btnEdit.Attributes.Add("onclick", "window.location.href='/V1/NonProfitAdministration/AddEditTeamRole.aspx?positionId=" + positionId + "&organizationId=" + organizationId + "'; return false;");
		btnAddRole.Attributes.Add("onclick", "window.location.href='/V1/NonProfitAdministration/AddEditTeamRole.aspx?organizationId=" + organizationId + "'; return false;");
		
		string requiresTrainingText = requiresTraining ? "<li>Previous Training Is Required for This Role</li>" : "<li>No Previous Training Required</li>";
		string requiresCertificationText = requiresCertification ? "<li>Certification Is Required for This Role</li>" : "<li>No Certification Is Required</li>";
		string sharedText = sharedPosition ? "<li>This Is A Globaly Shared Role</li>" : "<li>This Is An Internal Team Role</li>";

		litRequiresTraininig.Text = requiresTrainingText;
		litRequiresCertification.Text = requiresCertificationText;
		litSharedOrTeam.Text = sharedText;
		litPositionSummary.Text = Server.HtmlDecode(positionSummary);

		litRoleName.Text = !String.IsNullOrEmpty(programName) ? programName + ": " + positionName : positionName;
		litRoleDescription.Text = Server.HtmlDecode(description);
		litTrainingText.Text = Server.HtmlDecode(trainingText);
		litChecklist.Text = Server.HtmlDecode(trainingCheclist);
		litChecklistPrintable.Text = Server.HtmlDecode(trainingCheclist);
		litChecklistPostionName.Text = positionName + " Checklist";
		litChecklistPositionSummary.Text = Server.HtmlDecode(positionSummary);

		if (!String.IsNullOrEmpty(videoTrainingURL))
		{
			divTrainingVideo.Visible = true;
			Uri uri = new Uri(videoTrainingURL);
			string query = uri.Query;
			var queryParameters = HttpUtility.ParseQueryString(query);
			videoId = queryParameters["v"];
		}

		string deploymentStatusName = "<li>Remote Only</li>";
		switch (deploymentStatus)
		{
			case 1:
				deploymentStatusName = "<li>Remote Only</li>";
				break;
			case 2:
				deploymentStatusName = "<li>Deployment Only</li>";
				break;
			case 3:
				deploymentStatusName = "<li>Remote or Deployment</li>";
				break;
			default:
				deploymentStatusName = "<li>Remote Only</li>";
				break;
		}

		litDeploymentStatus.Text = deploymentStatusName;

	}

	protected void dlPositions_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			Literal litDeploymentStatus = (Literal)e.Item.FindControl("litDeploymentStatus");
			Literal litRoleName		= (Literal)e.Item.FindControl("litRoleName");
			HyperLink hypRoles		= (HyperLink)e.Item.FindControl("hypRoles");
			HtmlGenericControl iVideo = (HtmlGenericControl)e.Item.FindControl("iVideo");
			HtmlGenericControl iChecklist = (HtmlGenericControl)e.Item.FindControl("iChecklist"); 


			RepeaterItem dataItem	= (RepeaterItem)e.Item;

			//Total count of items and total cost.
			Guid positionId			= (Guid)DataBinder.Eval(dataItem.DataItem, "PositionId");
			string positionName		= (string)DataBinder.Eval(dataItem.DataItem, "Name");
			int deploymentStatus	= (int)DataBinder.Eval(dataItem.DataItem, "DeploymentStatus");
			string videoTrainingURL = (string)DataBinder.Eval(dataItem.DataItem, "VideoTrainingURL");
			string checkListText = (string)DataBinder.Eval(dataItem.DataItem, "CheckListText");
			var programId = DataBinder.Eval(e.Item.DataItem, "ProgramId");

			hypRoles.NavigateUrl	= "/V1/NonProfit/TeamRole.aspx?ProgramId=" + programId + "&organizationId=" + organizationId + "&positionId=" + positionId;

			litRoleName.Text = positionName;

			string deploymentStatusName = "Remote Only";
			switch (deploymentStatus)
			{
				case 1:
					deploymentStatusName = "Remote Only";
					break;
				case 2:
					deploymentStatusName = "Deployment Only";
					break;
				case 3:
					deploymentStatusName = "Remote or Deployment";
					break;
				default:
					deploymentStatusName = "Remote Only";
					break;
			}

			if(!String.IsNullOrEmpty(videoTrainingURL))
			{
				iVideo.Visible = true;
			}
			if (!String.IsNullOrEmpty(checkListText))
			{
				iChecklist.Visible = true;
			}

			litDeploymentStatus.Text = deploymentStatusName;
		}
	}
}