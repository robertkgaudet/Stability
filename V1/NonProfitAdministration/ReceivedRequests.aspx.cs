using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IdentityModel.Metadata;
using System.IdentityModel.Protocols.WSTrust;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_NonProfit_ReceivedRequests : BaseWebForm
{
	public string _logo;
	public string _teamName;
	public string _teamSquareLogo;
	public string _teamDescription;
	public string _pageName;
	public string _organizationId;
	public string _nonProfitDropDown;
	public string _coverImage;
	public string jsonEvents = string.Empty;
	public string availableDates = string.Empty;
	public string teamCounts = string.Empty;
	public string programId = string.Empty;

	protected void Page_Load(object sender, EventArgs e)
	{
		ucTeamFooter.PageName = "teamRolesPage";
		ucTeamHeader.PageName = "";

		#region HEADER PROPERTIES
		_organizationId = Request.QueryString["organizationId"];
		programId = Request.QueryString["programId"];

		string causePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["causePhotoFolder"].ToString();
		_coverImage = causePhotoFolder + "businesscoverimage.png";
		ucTeamHeader.CoverImage = _coverImage;

		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var organization = (from o in dc.Organizations
							where o.OrganizationId == new Guid(_organizationId)
							select new { o.Name, o.LogoSquare, o.Description, o.Logo, o.CoverImage, o.URLFriendlyName }).SingleOrDefault();

		MembershipUser user = Membership.GetUser();
		Guid currentUserId = Guid.Empty;
		if (user != null && user.ProviderUserKey != null)
		{
			currentUserId = (Guid)user.ProviderUserKey;
		}

		string squareLogo = "/V1/Images/Logo-Placeholder.png";
		if (organization != null)
		{
			var pendingTeamMembers = (from uo in dc.UserOrganizations
									  join p in dc.Profiles on uo.UserId equals p.UserId
									  where uo.OrganizationId == new Guid(_organizationId) 
									  && uo.Status == (int)RequestStatus.Pending
									  select new { p.UserId, uo.OrganizationId, ProfileName = p.Firstname + " " + p.Lastname }).ToList();

			if (pendingTeamMembers != null)
			{

				rptRequests.DataSource = pendingTeamMembers;
				rptRequests.DataBind();
			}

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

		ucTeamHeader._teamTitle = organization.Name;
		ucTeamHeader.TeamDescription = organization.Description;
		ucTeamFooter.OrganizationId = _organizationId;
		ucTeamHeader.OrganizationId = _organizationId;
		ucTeamHeader.TeamLogo = squareLogo;
		Master.FbImageType = "image/jpg";
		Master.FbURL = Request.Url.AbsoluteUri;
	}

	protected void rptRequests_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			// Get the data item
			var data = e.Item.DataItem;

			// Assuming the data item has UserId (Guid) and Firstname (string)
			Guid userId = (Guid)DataBinder.Eval(data, "UserId");
			string profileName = (string)DataBinder.Eval(data, "ProfileName");

			// Find the HyperLink control
			HyperLink hypUser = (HyperLink)e.Item.FindControl("hypUser");

			if (hypUser != null)
			{
				hypUser.Text = profileName;
				hypUser.NavigateUrl = "/V1/Member/Default.aspx?userId=" + userId;
			}
		}
	}


	[WebMethod]
	public static string UpdateUserStatus(Guid userId, Guid organizationId, int status, DateTime? reapplyDate = null)
	{
		try
		{
			using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
			{
				// Fetch the user organization data
				var userOrganization = dc.UserOrganizations
					.FirstOrDefault(uo => uo.UserId == userId && uo.OrganizationId == organizationId && uo.Status == (int)RequestStatus.Pending);

				if (userOrganization == null)
				{
					// Return a message for "not found"
					return "User or organization not found.";
				}
				else
				{
					int previousStatus = userOrganization.Status;

					UserOrganizationHistory userHistory = dc.UserOrganizationHistories
						.FirstOrDefault(uh => uh.UserOrganizationId == userOrganization.UserOrganizationId);

					// Update the history if it exists
					if (userHistory != null)
					{
						//Update the users history with this team.
						UserOrganizationHistory userOrganizationHistory = new UserOrganizationHistory();
						userOrganizationHistory.UserOrganizationHistoryId = Guid.NewGuid();
						userOrganizationHistory.PreviousStatus = previousStatus;
						userOrganizationHistory.UserOrganizationId = userOrganization.UserOrganizationId;
						userOrganizationHistory.UserId = userId;
						userOrganizationHistory.StatusChangedOn = DateTime.Now;
						if(reapplyDate.HasValue)
						{
							userOrganizationHistory.DateToReApply = reapplyDate;
						}
						dc.UserOrganizationHistories.InsertOnSubmit(userOrganizationHistory);
						dc.SubmitChanges();
					}

					string returnMessage = string.Empty;

					switch (status)
					{
						case 1:
							returnMessage = "User successfully added to the team.";
							break;

						case 2:
							returnMessage = "Request successfully rejected.";
							break;

						case 4:
							returnMessage = "Request successfully denied.";
							break;

						case 5:
							returnMessage = "User successfully blocked.";
							break;

						default:
							returnMessage = "User status unknown.";
							break;
					}

					// Update the user organization status
					userOrganization.Status = (int)status;
					dc.SubmitChanges();

					// Return a success message
					return returnMessage;
				}
			}
		}
		catch (Exception ex)
		{
			// Log the exception (optional: use a logging framework)
			// Return an error message
			return "An error occurred while processing the request: " + ex.Message;
		}
	}



	//[WebMethod]
	//public static string JoinTeam(Guid senderId, Guid organizationId)
	//{
	//	try
	//	{
	//		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
	//		{
	//			// Fetch the user organization data
	//			var userOrgData = dc.UserOrganizations
	//				.Where(rr => rr.UserId == senderId && rr.OrganizationId == organizationId)
	//				.Select(rr => new { rr.UserOrganizationId, rr.Status })
	//				.FirstOrDefault();

	//			if (userOrgData == null)
	//			{
	//				// Return a structured JSON response for "not found"
	//				return Newtonsoft.Json.JsonConvert.SerializeObject(new
	//				{
	//					success = false,
	//					message = "User or organization not found."
	//				});
	//			}

	//			// Fetch the user organization and history
	//			UserOrganization userOrg = dc.UserOrganizations
	//				.FirstOrDefault(u => u.UserOrganizationId == userOrgData.UserOrganizationId);

	//			UserOrganizationHistory userHistory = dc.UserOrganizationHistories
	//				.FirstOrDefault(uh => uh.UserOrganizationId == userOrgData.UserOrganizationId);

	//			if (userOrg != null)
	//			{

	//				int previousStatus = userOrgData.Status;
	//				// Update the history if it exists
	//				if (userHistory != null)
	//				{
	//					userHistory.PreviousStatus = previousStatus;
	//					userHistory.StatusChangedOn = DateTime.Now;
	//				}

	//				// Update the user organization status
	//				userOrg.Status = (int)RequestStatus.Approved;
	//				dc.SubmitChanges();

	//				// Return a success message
	//				return "User successfully added to the team.";
	//			}
	//		}

	//		// Return a failure message
	//		return "Failed to update user organization.";
	//	}
	//	catch (Exception ex)
	//	{
	//		// Log the exception (optional: use a logging framework)
	//		// Return an error message
	//		return "An error occurred while processing the request: " + ex.Message;
	//	}
	//}

	//[WebMethod]
	//public static string RejectRequest(Guid senderId, Guid organizationId)
	//{
	//	try
	//	{
	//		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
	//		{
	//			// Fetch the user organization data
	//			var userOrganization = dc.UserOrganizations
	//				.FirstOrDefault(uo => uo.UserId == senderId && uo.OrganizationId == organizationId);

	//			if (userOrganization == null)
	//			{
	//				// Return a message for "not found"
	//				return "User or organization not found.";
	//			}
	//			else
	//			{
	//				int previousStatus = userOrganization.Status;

	//				UserOrganizationHistory userHistory = dc.UserOrganizationHistories
	//					.FirstOrDefault(uh => uh.UserOrganizationId == userOrganization.UserOrganizationId);

	//				// Update the history if it exists
	//				if (userHistory != null)
	//				{
	//					userHistory.PreviousStatus = previousStatus;
	//					userHistory.StatusChangedOn = DateTime.Now;
	//					dc.SubmitChanges();
	//				}

	//				// Update the user organization status
	//				userOrganization.Status = (int)RequestStatus.RemovedByAdmin;
	//				dc.SubmitChanges();

	//				// Return a success message
	//				return "Request successfully rejected.";
	//			}
	//		}
	//	}
	//	catch (Exception ex)
	//	{
	//		// Log the exception (optional: use a logging framework)
	//		// Return an error message
	//		return "An error occurred while processing the request: " + ex.Message;
	//	}
	//}

	//[WebMethod]
	//public static string BlockUser(Guid senderId, Guid organizationId)
	//{
	//	try
	//	{
	//		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
	//		{
	//			// Fetch the user organization data
	//			var userOrgData = dc.UserOrganizations
	//				.Where(rr => rr.UserId == senderId && rr.OrganizationId == organizationId)
	//				.Select(rr => new { rr.UserOrganizationId, rr.Status })
	//				.FirstOrDefault();

	//			if (userOrgData == null)
	//			{
	//				// Return a message for "not found"
	//				return "User or organization not found.";
	//			}

	//			// Fetch the user organization and history
	//			UserOrganization userOrg = dc.UserOrganizations
	//				.FirstOrDefault(u => u.UserOrganizationId == userOrgData.UserOrganizationId);
	//			UserOrganizationHistory userHistory = dc.UserOrganizationHistories
	//				.FirstOrDefault(uh => uh.UserOrganizationId == userOrgData.UserOrganizationId);

	//			if (userOrg != null)
	//			{
	//				int previousStatus = userOrgData.Status;

	//				// Update the history if it exists
	//				if (userHistory != null)
	//				{
	//					userHistory.PreviousStatus = previousStatus;
	//					userHistory.StatusChangedOn = DateTime.Now;
	//				}

	//				// Update the user organization status
	//				userOrg.Status = (int)RequestStatus.Blocked;
	//				dc.SubmitChanges();

	//				// Return a success message
	//				return "User successfully blocked.";
	//			}
	//		}

	//		// Return a failure message
	//		return "Failed to update user organization.";
	//	}
	//	catch (Exception ex)
	//	{
	//		// Log the exception (optional: use a logging framework)
	//		// Return an error message
	//		return "An error occurred while processing the request: " + ex.Message;
	//	}
	//}

	//[WebMethod]
	//public static string DenyRequest(Guid senderId, Guid organizationId, DateTime reapplyDate)
	//{
	//	try
	//	{
	//		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
	//		{
	//			// Fetch the user organization data
	//			var userOrgData = dc.UserOrganizations
	//				.Where(rr => rr.UserId == senderId && rr.OrganizationId == organizationId)
	//				.Select(rr => new { rr.UserOrganizationId, rr.Status })
	//				.FirstOrDefault();

	//			if (userOrgData == null)
	//			{
	//				// Return a message for "not found"
	//				return "User or organization not found.";
	//			}

	//			// Fetch the user organization and history
	//			UserOrganization userOrg = dc.UserOrganizations
	//				.FirstOrDefault(u => u.UserOrganizationId == userOrgData.UserOrganizationId);
	//			UserOrganizationHistory userHistory = dc.UserOrganizationHistories
	//				.FirstOrDefault(uh => uh.UserOrganizationId == userOrgData.UserOrganizationId);

	//			if (userOrg != null)
	//			{
	//				int previousStatus = userOrgData.Status;

	//				// Update the history if it exists
	//				if (userHistory != null)
	//				{
	//					userHistory.PreviousStatus = previousStatus;
	//					userHistory.StatusChangedOn = DateTime.Now;
	//					userHistory.DateToReApply = reapplyDate;
	//				}

	//				// Update the user organization status
	//				userOrg.Status = (int)RequestStatus.Denied;
	//				dc.SubmitChanges();

	//				// Return a success message
	//				return "Request successfully denied.";
	//			}
	//		}

	//		// Return a failure message
	//		return "Failed to update user organization.";
	//	}
	//	catch (Exception ex)
	//	{
	//		// Log the exception (optional: use a logging framework)
	//		// Return an error message
	//		return "An error occurred while processing the request: " + ex.Message;
	//	}
	//}
}
#endregion