using System;
using System.Linq;
using System.Web.Security;
using CrowdRelief;
using System.Web.UI.WebControls;
using System.IdentityModel.Metadata;
using System.Collections.Specialized;
using System.Web.Routing;
using Twilio.TwiML.Voice;
using System.Web.Services;
using System.Security.Cryptography;
using Twilio.Rest.Api.V2010.Account.Usage.Record;

public partial class V1_Register : BaseWebForm
{
	public string disasterDropDown = string.Empty;
	public string nonProfitDropDown = string.Empty;
	public string preselectedDisasterJQuery = string.Empty;
	public string preselectedNonProfitJQuery = string.Empty;
	public string eventId = string.Empty;
	public string organizationId = string.Empty;
	string urlFriendlyName = string.Empty;

	protected void Page_Load(object sender, EventArgs e)
	{
		if (User.Identity.IsAuthenticated)
		{
			string urlRedirect = "/V1/NonProfit/TeamList.aspx?team=false";
			Organization usersPrimaryOrganization = GetUsersPrimaryOrganization(userId);

			if (usersPrimaryOrganization != null)
			{
				//Does the team have a deployment the user can join.
				urlRedirect = "/Team/" + usersPrimaryOrganization.URLFriendlyName;
			}

			Response.Redirect(urlRedirect);
		}

		if (!IsPostBack)
		{
			eventId = Request.QueryString["eventId"]; 
			urlFriendlyName = Request.QueryString["urlFriendlyName"];
			organizationId = Request.QueryString["organizationId"];

			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
			if (!String.IsNullOrEmpty(urlFriendlyName))
			{
				//Get and set the org id.
				var organizationIdCheck = (from o in dc.Organizations
										   where o.URLFriendlyName == urlFriendlyName
										   select new { o.OrganizationId }).SingleOrDefault();

				if(organizationIdCheck != null)
				{
					organizationId = organizationIdCheck.OrganizationId.ToString();
				}
			}

			if(!String.IsNullOrEmpty(organizationId))
			{
				//Get and set the org id.
				var organization = (from o in dc.Organizations
										   where o.OrganizationId == new Guid(organizationId)
										   select new { o.LogoSquare, o.Name, o.Description, o.Website }).SingleOrDefault();

				if(organization != null)
				{
					if (!String.IsNullOrEmpty(organization.LogoSquare))
					{
						imgLogo.ImageUrl = "/site/Images/Logos/" + organization.LogoSquare;
					}
					else
					{
						imgLogo.ImageUrl = "/V1/Images/Logo-Placeholder.png";
					}
					string organizationWebsite = string.Empty;
					if(!String.IsNullOrEmpty(organization.Website))
					{
						organizationWebsite = "<br/><a href='/w/" + urlFriendlyName + "' target='_blank'>More About This Organization <i class='pe-7s-back pe-rotate-90'></i></a> ";
					}
					litTeamName.Text = "Join " + organization.Name;
					litTeamDescription.Text = organization.Description + organizationWebsite;
					divStabilityBrand.Visible = false;
					divStabilityRegisterHeader.Visible = false;
				}

				//Hide the dropdown selector and pre-load the hidden field with the id of the selected team.
				divChooseNonprofit.Visible = false;
				divSelectedOrganization.Visible = true;
				hidOrganizationId.Value = organizationId;
			}
			else
			{
				//LoadDisasters();
				divChooseNonprofit.Visible = true;
				divSelectedOrganization.Visible = false;
				LoadNonProfits(organizationId, eventId);
			}

			string memberType = Request.QueryString["type"];

			if (!String.IsNullOrEmpty(memberType))
			{
				if (memberType == "survivor")
				{
					//Check for survivor, put into the survivor role.
				}
				else if (memberType == "helper")
				{
					//Check for member, put into the helper role.
				}
				else if (memberType == "nonprofitadministrator")
				{
					//Check for member, put into the helper role.
				}
			}
		}
	}

	protected void btnSubmit_Click(object sender, EventArgs e)
	{
		MembershipCreateStatus status;
		string passwordQuestion = "What time is lunch?";
		string firstName = txtFirstName.Text;
		string lastName = txtLastName.Text;
		string password = txtPassword.Text;
		string username = txtUsername.Text;
		string phoneNumber = txtPhoneNumber.Text;
		string passwordAnswer = "12:00";
		string email = txtEmail.Text;
		string urlRedirect = string.Empty;
		string eventName = string.Empty;
		Boolean deploymentSMS = chkMessageOptIn.Checked;
		//string eventId = hidEventId.Value;
		string organizationId = hidOrganizationId.Value;

		MembershipUser newUser = Membership.CreateUser(username, password, email, passwordQuestion, passwordAnswer, true, out status);
		// Log the user into the site
		FormsAuthentication.SetAuthCookie(username, true);

		if (newUser == null)
		{
			litError.Text = GetErrorMessage(status);
			divError.Visible = true;
		}
		else
		{
			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

			//Set the default team name and URL friendly name to GFHA
			string TeamName = "Ground Force Humanitarian Aid";
			string SquareLogo = "/V1/Images/Logo-Placeholder.png";
			string UrlFriendlyName = "GroundForce";
			string TeamOwnerName = "Rob Gaudet";
			string TeamOwnerEmail = "robgaudet@stability.org";

			urlRedirect = "/V1/Profile/EditSkills.aspx?register=true";

			if (!String.IsNullOrEmpty(organizationId))
			{
				//Add user to org they selected.
				UserOrganization userOrganization = new UserOrganization();
				userOrganization.UserOrganizationId = Guid.NewGuid();
				userOrganization.UserId = new Guid(newUser.ProviderUserKey.ToString());
				userOrganization.OrganizationId = new Guid(organizationId);
				userOrganization.ShowTeamLogo = false;
				userOrganization.IsVolunteerCoordinator = false;
				userOrganization.TeamVerifiedDate = null;
				userOrganization.IsPrimary = true;
				userOrganization.IsPreviousOwner = false;
				userOrganization.IsTeamAdministrator = false;
				userOrganization.IsOwner = false;
                userOrganization.Status = (int)RequestStatus.Pending;
                dc.UserOrganizations.InsertOnSubmit(userOrganization);
				dc.SubmitChanges();

				var organization = (from o in dc.Organizations
									join p in dc.Profiles on o.OwnerId equals p.UserId
									where o.OrganizationId == new Guid(organizationId)
									select new { TeamName = o.Name, SquareLogo = o.LogoSquare, o.URLFriendlyName, TeamOwnerName = p.Firstname + " " + p.Lastname }).SingleOrDefault();

				if(organization != null)
				{
					SquareLogo = !String.IsNullOrEmpty(organization.SquareLogo) ? "/site/Images/Logos/" + organization.SquareLogo : SquareLogo;
					TeamName  = organization.TeamName;
					UrlFriendlyName = organization.URLFriendlyName;
					TeamOwnerName = organization.TeamOwnerName;
				}
			}

			//Donation information.
			if (Request.QueryString["transactionId"] != null)
			{
				string transactionId = Request.QueryString["transactionId"].ToString();
				var donationDetail = dc.Donations.FirstOrDefault(x => x.TransactionId == transactionId);
				if (donationDetail != null && string.IsNullOrEmpty(donationDetail.FirstName) && string.IsNullOrEmpty(donationDetail.LastName) && string.IsNullOrEmpty(donationDetail.EmailAddress) && string.IsNullOrEmpty(donationDetail.PhoneNumber))
				{
					donationDetail.FirstName = firstName;
					donationDetail.LastName = lastName;
					donationDetail.EmailAddress = email;
					donationDetail.PhoneNumber = phoneNumber;
					donationDetail.UserId = new Guid(newUser.ProviderUserKey.ToString());
					dc.SubmitChanges();
				}
			}

			string role = Request.QueryString["role"];
			if (!string.IsNullOrEmpty(role) && role.ToLower() == "donor")
			{
				Roles.AddUserToRole(username, "Donor");
			}
			else
			{
				Roles.AddUserToRole(username, "Helper");
				Roles.AddUserToRole(username, "Volunteer");
				Roles.AddUserToRole(username, "Member");
			}

			Guid profileId = Guid.NewGuid();
			//Create a profile for this user.
			Profile userProfile = new Profile();
			userProfile.UserId = new Guid(newUser.ProviderUserKey.ToString());
			userProfile.ProfileId = profileId;
			userProfile.Firstname = firstName;
			userProfile.Lastname = lastName;
			userProfile.PhoneNumber = phoneNumber;
			userProfile.VettingActive = false;
			userProfile.VettingComplete = true;
			userProfile.PassedVetting = true;
			userProfile.DateVettingCompleted = DateTime.Now;
			userProfile.City = hfCityName.Value;
			userProfile.State = hfStateName.Value;
			userProfile.ReceiveDeploymentSMS = deploymentSMS;
			dc.Profiles.InsertOnSubmit(userProfile);
			dc.SubmitChanges();

			if(!String.IsNullOrEmpty(organizationId))
			{
				SquareLogo = "https://www.stability.org" + SquareLogo;

				//On team, send email with team information.
				ListDictionary ldEmailBodyReplacements = new ListDictionary();
				ldEmailBodyReplacements.Add("<% RecipientsName %>", firstName + " " + lastName);
				ldEmailBodyReplacements.Add("<% TeamName %>", TeamName);
				ldEmailBodyReplacements.Add("<% UrlFriendlyName %>", UrlFriendlyName);
				ldEmailBodyReplacements.Add("<% TeamOwnerName %>", TeamOwnerName);
				ldEmailBodyReplacements.Add("<% organizationId %>", organizationId);
				ldEmailBodyReplacements.Add("<% TeamLogo %>", SquareLogo);

				string error = string.Empty;
				Tools.SendEmail(
				string.Empty,
				"Welcome to Stability",
				ldEmailBodyReplacements,
				email,
				firstName,
				string.Empty,
				string.Empty,
				"~\\EmailTemplates\\NewUserOnTeam.html",
				out error);

				// Fetch all relevant users for the organization
				var volunteerCoordinators = from uo in dc.UserOrganizations
							 join o in dc.Organizations on uo.OrganizationId equals o.OrganizationId
							 join am in dc.aspnet_Memberships on uo.UserId equals am.UserId
							 join p in dc.Profiles on uo.UserId equals p.UserId
							 where uo.OrganizationId == new Guid(organizationId) && (uo.IsVolunteerCoordinator == true) // Include team owner and volunteer coordinators
							 select new
							 {
								 EmailAddress = am.Email,
								 TeamName = o.Name
							 };

				var teamOwner = (from uo in dc.UserOrganizations
									join am in dc.aspnet_Memberships on uo.UserId equals am.UserId
									join p in dc.Profiles on uo.UserId equals p.UserId
									where uo.OrganizationId == new Guid(organizationId) && (uo.IsOwner == true) // Include team owner and volunteer coordinators
									select new
									{
										EmailAddress = am.Email,
										FirstName = p.Firstname,
										TeamOwnerName = (uo.IsOwner ? p.Firstname + " " + p.Lastname : null), // Only set TeamOwnerName for the owner
										TeamOwnerEmail = (uo.IsOwner ? am.Email : null), // Only set TeamOwnerName email for the owner
										UserId = uo.UserId,
										IsOwner = uo.IsOwner, // Flag to identify the owner
										IsVolunteerCoordinator = uo.IsVolunteerCoordinator // Flag for volunteer coordinators
									}).Take(1).SingleOrDefault();

				if(teamOwner != null)
				{ 
					TeamOwnerEmail = teamOwner.TeamOwnerEmail; // Team owner's email
					TeamOwnerName = teamOwner.TeamOwnerName ?? "Team Owner"; // Default value if result is null
				}
				// Build the CC email object
				string ccEmails = string.Join(",", volunteerCoordinators.Select(r => r.EmailAddress));

				ListDictionary ldCCEmailBodyReplacements = new ListDictionary();
				ldCCEmailBodyReplacements.Add("<% NewMembersName %>", firstName + " " + lastName); // New member's name

				// Ensure result is not null or empty before accessing properties
				var volunteerCoordinatorResults = volunteerCoordinators.FirstOrDefault();
				if (volunteerCoordinatorResults != null)
				{
					TeamName = volunteerCoordinatorResults.TeamName ?? "Your Team"; // Default value if result is null
					ldCCEmailBodyReplacements.Add("<% TeamName %>", volunteerCoordinatorResults.TeamName); // Team name
					ldCCEmailBodyReplacements.Add("<% TeamOwnerName %>", teamOwner != null ? teamOwner.TeamOwnerName ?? string.Empty : "Team Owner"); // Team owner's name
				}
				else
				{
					ldCCEmailBodyReplacements.Add("<% TeamName %>", TeamName); // Default value if result is null
					ldCCEmailBodyReplacements.Add("<% TeamOwnerName %>", TeamOwnerName); // Default value if result is null
				}

				// Replace the null propagating operator with a traditional null check
				ldCCEmailBodyReplacements.Add("<% UserId %>", newUser != null && newUser.ProviderUserKey != null ? newUser.ProviderUserKey.ToString() : string.Empty); // New user's ID
				error = string.Empty;
				Tools.SendEmail(
					TeamOwnerName + ", A New Member Named " + firstName + " " + lastName + " Has Joined " + TeamName,
					TeamOwnerName + ", A New Member Named " + firstName + " " + lastName + " Has Joined " + TeamName,
					ldCCEmailBodyReplacements,
					TeamOwnerEmail, // All recipients' emails as CC
					TeamOwnerName, // No primary recipient
					"Stability - Disaster Ready Communities",
					"support@stability.org",
					"~\\EmailTemplates\\NewUserCCOwner.html",
					out error,
					"robgaudet@stability.org",
					ccEmails);

			}
			else
			{
				//Not on team, send email without team information.
				//On team, send email with team information.
				ListDictionary ldEmailBodyReplacements = new ListDictionary();
				ldEmailBodyReplacements.Add("<% RecipientsName %>", firstName + " " + lastName);

				string error = string.Empty;
				Tools.SendEmail(
				string.Empty,
				"Welcome to Stability",
				ldEmailBodyReplacements,
				email,
				firstName,
				string.Empty,
				string.Empty,
				"~\\EmailTemplates\\NewUserNoTeam.html",
				out error,
				"robgaudet@stability.org");
			}

			Response.Redirect(urlRedirect);
		}
	}

	public void LoadNonProfits(string organizationId, string eventId)
	{
		//Only use this if the person selected Volunteer.
		//If they have chosen an event filter down the volunteer orgs working on the event otherwise show all events.
		//If a nonprofitid is sent on the QS filter down to just that nonprofit.
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

		if (!String.IsNullOrEmpty(organizationId))
		{
			//Filter to just this nonprofit.
			var nonProfit = (from o in dc.Organizations
							 where o.OrganizationId == new Guid(organizationId)
							 && o.IsActive == true
							 select new { o }).SingleOrDefault();

			nonProfitDropDown = nonProfitDropDown + "<li id=\"" + nonProfit.o.OrganizationId + "\"><a href=\"#\">" + nonProfit.o.Name + "</a></li>" + Environment.NewLine;

			preselectedNonProfitJQuery = "$(\"#btn-NonProfitDropdown.nonProfit\").html('" + nonProfit.o.Name + "');";
			hidOrganizationId.Value = organizationId;
		}
		else
		{
			if (!String.IsNullOrEmpty(eventId))
			{
				//If they chose an event, filter to orgs that are added to the event.
				var nonProfits = from o in dc.Organizations
								 join oe in dc.OrganizationEvents on o.OrganizationId equals oe.OrganizationId
								 where oe.EventId == new Guid(eventId)
								&& o.IsActive == true
								 orderby o.Name
								 select new { o, oe };

				nonProfitDropDown = nonProfitDropDown + "<li><a href=\"#\">------ None ------</a></li>" + Environment.NewLine;
				foreach (var nonProfit in nonProfits)
				{
					nonProfitDropDown = nonProfitDropDown + "<li id=\"" + nonProfit.o.OrganizationId + "\"><a href=\"#\">" + nonProfit.o.Name + "</a></li>" + Environment.NewLine;
				}
			}
			else
			{
				//Load all available non-profits
				//If they chose an event, filter to orgs that are added to the event.
				var nonProfits = from o in dc.Organizations
								 where o.IsActive == true
								 orderby o.Name
								 select new { o };


				nonProfitDropDown = nonProfitDropDown + "<li><a href=\"#\">------ None ------</a></li>" + Environment.NewLine;
				foreach (var nonProfit in nonProfits)
				{
					nonProfitDropDown = nonProfitDropDown + "<li id=\"" + nonProfit.o.OrganizationId + "\"><a href=\"#\">" + nonProfit.o.Name + "</a></li>" + Environment.NewLine;
					organizationId = nonProfit.o.OrganizationId.ToString();
				}

				if (nonProfits.Count() == 1)
				{
					hidOrganizationId.Value = organizationId;
				}
			}
		}
	}

	public string GetErrorMessage(MembershipCreateStatus status)
	{
		switch (status)
		{
			case MembershipCreateStatus.DuplicateUserName:
				return "Username already exists. Please enter a different user name.";

			case MembershipCreateStatus.DuplicateEmail:
				return "That e-mail address already exists, do you need to sign in?<br><a class=\"alert-link\" href=\"Login.aspx\">Sign In</a>";

			case MembershipCreateStatus.InvalidPassword:
				return "The password provided is invalid. Please enter a password with 8 characters that includes a character and a number.";

			case MembershipCreateStatus.InvalidEmail:
				return "The e-mail address provided is invalid. Please check the value and try again.";

			case MembershipCreateStatus.InvalidAnswer:
				return "The password retrieval answer provided is invalid. Please check the value and try again.";

			case MembershipCreateStatus.InvalidQuestion:
				return "The password retrieval question provided is invalid. Please check the value and try again.";

			case MembershipCreateStatus.InvalidUserName:
				return "The user name provided is invalid. Please check the value and try again.";

			case MembershipCreateStatus.ProviderError:
				return "The authentication provider returned an error. Please verify your entry and try again. If the problem persists, please contact your system administrator.";

			case MembershipCreateStatus.UserRejected:
				return "The user creation request has been canceled. Please verify your entry and try again. If the problem persists, please contact your system administrator.";

			default:
				return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator.";
		}
	}
}