using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Data.SqlTypes; // <-- add this
using System.Drawing.Printing;
using System.IdentityModel.Metadata;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class V1_NonProfit_DeploymentBoard : BaseWebForm
{

	public string organizationId = string.Empty;
	public string organizationEventId = string.Empty;
	public string urlFriendlyName = string.Empty;
	public string urlFriendlyCampaignName = string.Empty;
	public string organizationLogo = string.Empty;
	public string teamName = string.Empty;
	public DateTime deploymentDate;
	
	public string _organizationEventId = string.Empty;
	public string _disasterName;
	public string _deploymentStatus;
	public string _deploymentName;
	public string _deploymentAddress;
	public string _deploymentBeginDate;
	public string _deploymentEndDate;
	public string _elderlyPopulation;
	public string _disasterType;
	public string _deploymentCounty;
	public string _totalDaysDeployed;
	public string _currentDaysDeployed;
	public string _totalVolunteersToday;
	public string _totalVolunteersDeployed;
	public string _totalHoursToday;
	public string _totalFinancialImpactToday;
	public string profilePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["profilePhotoFolder"].ToString();
	public TeamRoles teamRoles;

	protected void Page_Load(object sender, EventArgs e)
	{
		_organizationEventId = Request.QueryString["organizationEventId"];
		//When there is more than one deployment active on the deployment date then let the user select which deployment to view.
		if (!IsPostBack)
		{
			urlFriendlyName		    = Request.QueryString["urlFriendlyName"];
			deploymentDate			= DateTime.Parse(Request.QueryString["deploymentDate"]);
			urlFriendlyCampaignName = Request.QueryString["urlFriendlyCampaignName"];

			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
			if (!String.IsNullOrEmpty(urlFriendlyName))
			{
				//Use the deployment date and get a list of the active deployments then let the user select between board with deployments.
				//if there is no deployment then just load the board.

				//Get and set the org id.
				var organization = (from o in dc.Organizations
										   where o.URLFriendlyName == urlFriendlyName
										   select o).SingleOrDefault();
				
				teamName = organization.Name;
				organizationId = organization.OrganizationId.ToString();
				teamRoles = TeamRoleService.GetTeamRoles(userId, new Guid(organizationId), User.IsInRole("Administrator"));

				btnEditTime.Visible = false;
				if (teamRoles.IsTeamAdministrator || teamRoles.IsSiteAdministrator || teamRoles.IsTeamOwner)
				{
					btnOpenTimesheet.Visible = true;
					//btnEditTime.Visible = true;
					divPersonalInfo.Visible = true;
				}

				string squareLogo = "/V1/Images/Logo-Placeholder.png";
				if (!string.IsNullOrEmpty(organization.LogoSquare))
				{
					squareLogo  = "/site/Images/Logos/" + organization.LogoSquare;
				}

				imgTeamLogo.ImageUrl = squareLogo;



				bool multipleDeploymentsExist = false;

				//If null, then there is more than one active deployment on the deployment date.
				organizationEventId = ListActiveDeployments(organizationId, deploymentDate, out multipleDeploymentsExist);

				//If organizationEventId is null and multipleDeploymentsExist is true
				//then there is more than one active deployment on the deployment date.

				if (multipleDeploymentsExist && String.IsNullOrEmpty(_organizationEventId))
				{
					//Show deployment selection div.
					organizationEventId = _organizationEventId;
				}
				else
				{
					divHideDeploymentSelect.Visible = false;
				}

				if(!String.IsNullOrEmpty(_organizationEventId))
				{
					organizationEventId = _organizationEventId;
					divHideDeploymentSelect.Visible = true;
				}
				
				//Load team board data even if no deployments exist.
				BindParticipants(organizationId, deploymentDate, organizationEventId);

				if (!String.IsNullOrEmpty(organizationEventId))
				{
					//Always load the selected deployment.
					if(!String.IsNullOrEmpty(_organizationEventId))
					{
						organizationEventId = _organizationEventId;
					}
					//There is more than one active deployment on the deployment date.
					LoadReportData(organizationId, organizationEventId, deploymentDate);
				}
				else
				{
					if(multipleDeploymentsExist)
					{
						_deploymentName = "Choose a Deployment";
					}
					else
					{
						_deploymentName = "There are no active deployments.";
					}
				}

				// Assign it to your QR control
				Qr1.Url = "https://stability.org/V1/TrackTime.aspx?organizationEventId=" + organizationEventId;
			}
		}
	}

	public void LoadReportData(string organizationId, string organizationEventId, DateTime deploymentDate)
	{
		if (deploymentDate != null && !String.IsNullOrEmpty(organizationEventId))
		{
			// Fetch deployment details
			var service = new DeploymentDetailsService();
			var deploymentDetails = service.GetDeploymentDetails(
				organizationEventId: new Guid(organizationEventId),
				organizationId: new Guid(organizationId), // Replace with actual OrganizationId
				todaysDate: deploymentDate
			);

			if (deploymentDetails != null)
			{
				_disasterName = deploymentDetails.DisasterName;
				_deploymentStatus = deploymentDetails.DeploymentStatus;
				_deploymentName = deploymentDetails.DeploymentName;
				if (deploymentDetails.Location != null)
				{
					_deploymentAddress = deploymentDetails.Location.StreetAddress
						+ "<br>" + deploymentDetails.Location.City
						+ ", " + deploymentDetails.Location.State
						+ " " + deploymentDetails.Location.Zip;
				}
				_deploymentBeginDate = deploymentDetails.DeploymentBeginDate != null ? Convert.ToDateTime(deploymentDetails.DeploymentBeginDate).ToShortDateString() : "N/A";
				_deploymentEndDate = deploymentDetails.DeploymentEndDate != null ? Convert.ToDateTime(deploymentDetails.DeploymentEndDate).ToShortDateString() : "N/A";
				//_elderlyPopulation = deploymentDetails
				_disasterType = deploymentDetails.DisasterType;
				if (deploymentDetails.Location != null)
				{
					_deploymentCounty = deploymentDetails.Location.County;
				}
				_totalDaysDeployed = deploymentDetails.TotalDaysDeployed.ToString("N0");
				_currentDaysDeployed = deploymentDetails.CurrentDaysDeployed.ToString("N0");
				_totalVolunteersToday = deploymentDetails.Volunteers.TotalVolunteersToday.ToString("N0");
				_totalVolunteersDeployed = deploymentDetails.Volunteers.TotalDeployedVolunteers.ToString("N0");
				_totalHoursToday = deploymentDetails.Volunteers.TotalHoursToday.ToString("NO");
				_totalFinancialImpactToday = deploymentDetails.Volunteers.TotalImpactOfDeployment.ToString("C");
			}
		}
	}

	private string ListActiveDeployments(string organizationId, DateTime deploymentDate, out bool multipleDeploymentsExists)
	{
		multipleDeploymentsExists = false;
		//List deplyments active on the deployment date.
		using (var dc = new CrowdReliefDBDataContext())
		{
			// Parse the date from the query string
			// Filter OrganizationEvents based on the deploymentDate
			var organizationEvents = (from oe in dc.OrganizationEvents
									  where oe.OrganizationId == new Guid(organizationId)
											&& oe.BeginDate <= deploymentDate // On or after the BeginDate
											&& oe.EndDate >= deploymentDate   // On or before the EndDate
									  orderby oe.BeginDate descending
									  select new
									  {
										  oe.OrganizationEventId,
										  oe.CampaignName // Use CampaignName for the label
									  }).ToList();

			lblDeploymentCount.Text = "No deployments/events found for " + deploymentDate.ToShortDateString() + ".";

			if (organizationEvents.Count > 0)
			{
				var topRecord = organizationEvents.First();
				lblDeploymentCount.Text = organizationEvents.Count + " deployments/events found for " + deploymentDate.ToShortDateString() + ".";
				if (organizationEvents.Count == 1 || String.IsNullOrEmpty(organizationEventId))
				{
					//Only one organizationEventId event.
					organizationEventId = topRecord.OrganizationEventId.ToString();
				}

				if (organizationEvents.Count > 1)
				{
					multipleDeploymentsExists = true;
					// Serialize the data to JSON for use in JavaScript
					var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
					string organizationEventsJson = serializer.Serialize(organizationEvents);

					// Register the JSON data as a JavaScript variable
					ClientScript.RegisterStartupScript(this.GetType(), "OrganizationEventsData",
						string.Format("var organizationEvents = {0};", organizationEventsJson), true);

					divHideDeploymentSelect.Visible = true;
				}
			}

			//Will be null if there is more than one active deployment.
			return organizationEventId;
		}
	}


	protected void rptParticipants_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
			return;

		var dataItem = (RepeaterItem)e.Item;

		// --- Controls (may be null if template changes) ---
		var litParticipantPhone			= e.Item.FindControl("litParticipantPhone") as Literal;
		//var litLastActivity			= e.Item.FindControl("litLastActivity") as Literal;
		var litRank						= e.Item.FindControl("litRank") as Literal; 
		//var litTotalTime				= e.Item.FindControl("litTotalTime") as Literal;
		var litPositionName				= e.Item.FindControl("litPositionName") as Literal;
		var litTimeIn					= e.Item.FindControl("litTimeIn") as Literal;
		var imgProfilePhoto				= e.Item.FindControl("imgProfilePhoto") as Image;
		var divGridItem					= e.Item.FindControl("divGridItem") as HtmlGenericControl;
		var spanHTML					= e.Item.FindControl("spanHTML") as HtmlGenericControl; 
		var divRank						= e.Item.FindControl("divRank") as HtmlGenericControl; 

		// --- Safe Eval helpers (null/DBNull-tolerant) ---
		Func<string, string> getString = field =>
		{
			object o = DataBinder.Eval(dataItem.DataItem, field);
			return (o == null || o == DBNull.Value) ? null : o.ToString();
		};

		Func<string, DateTime?> getDateTime = field =>
		{
			object o = DataBinder.Eval(dataItem.DataItem, field);
			if (o == null || o == DBNull.Value) return null;
			if (o is DateTime) return (DateTime)o;
			DateTime dt;
			return DateTime.TryParse(o.ToString(), out dt) ? (DateTime?)dt : null;
		};

		Func<string, Guid?> getGuid = field =>
		{
			object o = DataBinder.Eval(dataItem.DataItem, field);
			if (o == null || o == DBNull.Value) return null;
			if (o is Guid) return (Guid)o;
			Guid g;
			return Guid.TryParse(o.ToString(), out g) ? (Guid?)g : null;
		};

		// --- Extract values from the SP row ---
		string fullName				= getString("Fullname");
		string phone				= getString("PhoneNumber");
		string email				= getString("Email");
		string positionName			= getString("PositionName");
		string arrivalText			= getString("ArrivalTimeText");    // "HH:mm:ss" or null
		string departureText		= getString("DepartureTimeText");  // "HH:mm:ss" or null
		//DateTime? timeIn			= getDateTime("TimeIn");           // from sproc
		//DateTime? timeOut			= getDateTime("TimeOut");          // from sproc
		DateTime? lastActivityDate	= getDateTime("LastActivityDate");
		Guid? userIdOpt				= getGuid("UserId");
		bool HasTimeToday			= (bool)DataBinder.Eval(dataItem.DataItem, "HasTimeToday");

		if (!userIdOpt.HasValue) return;
		Guid userId = userIdOpt.Value;

		//if (litLastActivity != null)
		//{
		//	if (lastActivityDate.HasValue)
		//	{
		//		// Example: "Last active: Sep 3, 2025 11:42 AM"
		//		litLastActivity.Text = "Active: " + lastActivityDate.Value.ToString("MMM d, yyyy h:mm tt");
		//	}
		//	else
		//	{
		//		litLastActivity.Text = "Active: N/A";
		//	}
		//}

		Stability.UserRank userRank = Stability.UserRank.Load(userId, new Guid(organizationId));
		if(userRank != null)
		{ 
			//litTotalTime.Text = "Total Hours: " + userRank.VolunteerHours.ToString();
			litRank.Text = "<span style='font-size:10px;'>RANK:</span>" + userRank.RankPosition.ToString();
			divRank.Visible = true;
		}
		// ---- Position / assigned shift text (uses ArrivalTimeText / DepartureTimeText) ----
		if (litPositionName != null)
		{
			string shiftText = string.Empty;

			// Try to pretty-format "HH:mm:ss" strings to "h:mm tt"
			Func<string, string> fmtHmsToAmPm = s =>
			{
				if (string.IsNullOrWhiteSpace(s)) return null;
				TimeSpan ts;
				if (TimeSpan.TryParse(s, out ts))
					return DateTime.Today.Add(ts).ToString("h:mm tt");
				return s; // fallback: show raw string if parse fails
			};

			string inTxt = fmtHmsToAmPm(arrivalText);
			string outTxt = fmtHmsToAmPm(departureText);

			if (!string.IsNullOrEmpty(inTxt) || !string.IsNullOrEmpty(outTxt))
				shiftText = (inTxt ?? "") + (!string.IsNullOrEmpty(outTxt) ? " - " + outTxt : "");

			if (!string.IsNullOrWhiteSpace(positionName) && !string.IsNullOrWhiteSpace(shiftText))
				litPositionName.Text = positionName + " <br>" + shiftText;
			else if (!string.IsNullOrWhiteSpace(positionName))
				litPositionName.Text = positionName;
			else if (!string.IsNullOrWhiteSpace(shiftText))
				litPositionName.Text = shiftText;
			else
				litPositionName.Text = "";
		}

		// ---- Phone/Email (role-gated) ----
		if (litParticipantPhone != null)
		{
			if (!string.IsNullOrWhiteSpace(phone) && teamRoles != null && (teamRoles.IsTeamAdministrator || teamRoles.IsTeamMember || teamRoles.IsTeamOwner))
			{
				litParticipantPhone.Text = BaseWebForm.FormatPhoneNumberAsLink(phone);
			}
			else
			{
				litParticipantPhone.Text = "";
			}
		}

		// ---- Team logo control ----
		var ucTeamLogo = e.Item.FindControl("ucTeamLogo") as V1_UserControls_TeamLogo;
		if (ucTeamLogo != null)
		{
			ucTeamLogo.UserId = userId;
			ucTeamLogo.LoadNameWithBadges();
		}

		// ---- Profile photo (DB lookup only for the photo) ----
		string photo = getString("ProfilePhoto");
		if (imgProfilePhoto != null)
		{
			imgProfilePhoto.ImageUrl = !string.IsNullOrEmpty(photo)
				? profilePhotoFolder + photo
				: profilePhotoFolder + "profilepicture.png";
		}


		// ---- Timecard block (uses TimeIn/TimeOut from SP; no Timesheet query) ----
		//if (litTimeIn != null)
		//{
		//	if (timeIn.HasValue)
		//	{
		//		string timeInFormatted = timeIn.Value.ToString("h:mm tt");
		//		string timeOutFormatted = timeOut.HasValue
		//								  ? " - " + timeOut.Value.ToString("h:mm tt")
		//								  : " - N/A";
		//		litTimeIn.Text = "Today's Timecard&nbsp;<br>&nbsp;" + timeInFormatted + timeOutFormatted;
		//	}
		//	else
		//	{
		//		spanHTML.Visible = false;
		//	}
		//}

		// ---- Data attributes / CSS flags (based on TimeIn presence) ----
		if (divGridItem != null)
		{
			// add 'timesheet-active' if they have a TimeIn
			var existing = divGridItem.Attributes["class"];
			if (HasTimeToday)
			{
				divGridItem.Attributes["class"] = (string.IsNullOrEmpty(existing) ? "" : (existing + " ")) + "timesheet-active grid-item text-left";
			}
			else
			{
				// ensure base classes exist even without timesheet-active
				if (string.IsNullOrEmpty(existing))
					divGridItem.Attributes["class"] = "grid-item text-left";
			}

			// Common data attributes your modal expects
			divGridItem.Attributes["data-fullname"]																	= fullName;
			divGridItem.Attributes["data-userid"]																	= userId.ToString();
			divGridItem.Attributes["data-phone"]																	= phone.ToString();
			divGridItem.Attributes["data-email"]																	= email.ToString();
			if (!string.IsNullOrEmpty(organizationId)) divGridItem.Attributes["data-organizationid"]				= organizationId;
			if (!string.IsNullOrEmpty(organizationEventId)) divGridItem.Attributes["data-organizationeventid"]		= organizationEventId;

			// We no longer have TimesheetId/IsApproved from the SP—set safe defaults or remove if not needed
			divGridItem.Attributes["data-timesheetid"]																= "";                  // no id from SP
			divGridItem.Attributes["data-isapproved"]																= "false";             // default (adjust if you add it to SP later)

			//divGridItem.Attributes["data-timein"]																	= timeIn.HasValue ? timeIn.Value.ToString("h:mm tt") : "NA";
			//divGridItem.Attributes["data-timeout"]																	= timeOut.HasValue ? timeOut.Value.ToString("h:mm tt") : "NA";
		}
	}

	[WebMethod]
	public static object GetUserEventPositions(string userId, string organizationEventId)
	{
		if(!String.IsNullOrEmpty(organizationEventId))
		{ 
			using (var dc = new CrowdReliefDBDataContext()) // Replace with your actual DataContext
			{
				var results = (from ep in dc.ClaimedPositions
							   join op in dc.OpenPositions on ep.OrganizationEventPositionId equals op.OrganizationEventPositionId
							   join pr in dc.Profiles on ep.UserId equals pr.UserId
							   join am in dc.aspnet_Memberships on pr.UserId equals am.UserId
							   where op.OrganizationEventId == new Guid(organizationEventId)
							   && ep.UserId == new Guid(userId)
							   select new
							   {
								   Fullname = pr.Firstname + " " + pr.Lastname,
								   op.ArrivalTime,
								   op.DepartureTime,
								   op.IsRemote,
								   PositionName = op.Position.Name,
								   op.DeploymentDate,
								   am.LastLoginDate,
								   pr.PhoneNumber,
								   am.Email,
								   ep.UserId
							   }).Distinct().OrderBy(o => o.DeploymentDate).ToList();

				// Handle formatting and null values after retrieval
				var formattedResults = results.Select(r => new
				{
					r.Fullname,
					r.ArrivalTime,
					r.DepartureTime,
					r.IsRemote,
					r.PositionName,
					DeploymentDate = r.DeploymentDate.HasValue
						? r.DeploymentDate.Value.ToString("ddd, MMM dd, yyyy")
						: "TBD", // Format the date and handle nulls
					r.LastLoginDate,
					r.PhoneNumber,
					r.Email,
					r.UserId
				}).ToList();

				return formattedResults.ToList();
			}
		}
		else
		{ return null; }
	}

	[WebMethod]
	public static object UpdateTimesheetOrSlider(string timesheetId, string userId, string organizationId, string organizationEventId, string timeIn, string timeOut, int hours, string deploymentDate)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			TimesheetBase timesheetBase = new TimesheetBase();
			return timesheetBase.UpdateTimesheetOrSlider(
				dc, timesheetId, userId, organizationId, organizationEventId, timeIn, timeOut, hours, deploymentDate);
		}
	}

	private IList<ParticipantRow> GetTopParticipants(Guid organizationId, Guid? organizationEventId, DateTime deploymentDate)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			const string sql = "EXEC dbo.GetDeploymentParticipantsTop100 {0}, {1}, {2}";

			// If null -> Guid.Empty
			var evtIdWireValue = organizationEventId ?? Guid.Empty;	

			return dc.ExecuteQuery<ParticipantRow>(sql, organizationId, evtIdWireValue, deploymentDate).ToList();
		}
	}

	protected void BindParticipants(string organizationId, DateTime deploymentDate, string organizationEventId)
	{
		//Response.Write("<br>organizationEventId="  + organizationEventId);
		//Response.Write("<br>organizationId="  + organizationId);
		//Response.Write("<br>deploymentDate="  + deploymentDate);
		Guid orgGuid = new Guid(organizationId);

		Guid? evtGuid = null;
		if (!string.IsNullOrEmpty(organizationEventId))
		{
			evtGuid = new Guid(organizationEventId);
		}

		// assuming GetTopParticipants takes a nullable Guid for evtId
		var participants = GetTopParticipants(orgGuid, evtGuid, deploymentDate);

		rptParticipants.DataSource = participants;
		rptParticipants.DataBind();
	}

}
public sealed class ParticipantRow
{
	public Guid UserId { get; set; }
	public Guid? OrganizationEventId { get; set; }

	public string Firstname { get; set; }
	public string Lastname { get; set; }
	public string Fullname { get; set; }
	public string PhoneNumber { get; set; }
	public string Address { get; set; }
	public string City { get; set; }
	public string State { get; set; }
	public string Zip { get; set; }
	public string ContactMethod { get; set; }
	public string Title { get; set; }
	public string Photo { get; set; }
	public bool? VettingActive { get; set; }

	public bool HasTimeToday {get; set;}

	public string Email { get; set; }
	public DateTime? LastLoginDate { get; set; }
	public DateTime? LastActivityDate { get; set; }

	public string PositionName { get; set; }

	// changed from TimeSpan? -> string to avoid time(0) mapping issues
	public string ArrivalTimeText { get; set; }
	public string DepartureTimeText { get; set; }

	public bool HasClaimedPosition { get; set; }
	public DateTime? TimeIn { get; set; }
	public DateTime? TimeOut { get; set; }

	public int RankTier { get; set; }
	public string ProfilePhoto { get; set; }
}