using CrowdRelief;
using iTextSharp.text.pdf.parser.clipper;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.ServiceModel.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Twilio.Rest.Messaging.V1.Service;

public partial class V1_NewTicket : BaseWebForm
{
	public string disasterDropDown = string.Empty;
	public string housingDropDown = string.Empty;
	public string recoveryDropDown = string.Empty;

	string eventId = HttpContext.Current.Request.QueryString["eventId"];
	public string preselectedDisasterJQuery = string.Empty;
	bool userIsAssociatedWithNonProfit = false;
	public string disasterSurvivorStoryCategoryId = ConfigurationManager.AppSettings["disasterSurvivorStoryCategoryId"].ToString();
	public string organizationId = HttpContext.Current.Request.QueryString["organizationId"];//Cajun Navy Foundation.
	public bool createNewUserAccount = false;
	public bool associateTicketWithOrganization = false;
	public string email = string.Empty;
	public string profileNumber = string.Empty;
	public string ticketNumber = string.Empty;
	public Guid helpId = new Guid();
	public string urlFriendlyName = string.Empty;

	protected void Page_Load(object sender, EventArgs e)
	{
		litEventName.Text = "Create a New Help Request Ticket";

		if (!IsPostBack)
		{
			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();


			urlFriendlyName = Request.QueryString["urlFriendlyName"];
			if (!String.IsNullOrEmpty(urlFriendlyName))
			{
				//Get and set the org id.
				var organizationIdCheck = (from o in dc.Organizations
										   where o.URLFriendlyName == urlFriendlyName
										   select new { o.OrganizationId }).Take(1).SingleOrDefault();

				if (organizationIdCheck != null)
				{
					organizationId = organizationIdCheck.OrganizationId.ToString();
					// You can now use organizationId safely
				}
			}

			if (!String.IsNullOrEmpty(organizationId))
			{ 
				var organization = (from o in dc.Organizations
						   where o.OrganizationId == new Guid(organizationId)
						   select new { o.Name, o.Description, o.LogoSquare }).SingleOrDefault();

				litTeamName.Text = organization.Name + " will get your help request ticket.";
				divTeamName.Visible = true;
				if (!String.IsNullOrEmpty(organization.LogoSquare))
				{
					imgLogo.ImageUrl = "/site/Images/Logos/" + organization.LogoSquare;
				}
				else
				{
					imgLogo.ImageUrl = "/V1/Images/Logo-Placeholder.png";
				}
				litTeamDescription.Text = organization.Description;
			}

			if (!User.Identity.IsAuthenticated)
			{
				//NOT SIGNED IN USER
				createNewUserAccount = true;
			}
			else
			{
				createNewUserAccount = false;
				lblPersonalInformtion.Text = "Because you are currently signed in, your contact information has been pre-loaded.";

				//Populate the field with this users info, they can change it when they submit
				var user = System.Web.Security.Membership.GetUser();
				if (user != null)
				{
					email = user.Email;
				}

				var profile = (from p in dc.Profiles
								where p.UserId == userId
								select p).SingleOrDefault();

				//Populate the info fields.
				txtEmailAddress.Value = email;
				txtPhonenumber.Value = profile.PhoneNumber;
				txtFirstname.Value = profile.Firstname;
				txtLastname.Value = profile.Lastname;
				profileNumber = profile.ProfileNumber.ToString();
			}
			LoadDisasters();
			LoadHousing();
			LoadQualifiers();
			LoadBasicNeeds();
			LoadRecoveryStages();
		}
	}

	protected void btnSubmit_Click(object sender, EventArgs e)
	{
		if (!String.IsNullOrEmpty(organizationId))
		{
			associateTicketWithOrganization = true;
		}
		else
		{
			associateTicketWithOrganization = false;
		}

		if (!User.Identity.IsAuthenticated)
		{
			//NOT SIGNED IN USER
			createNewUserAccount = true;
		}
		else
		{
			//SIGNED IN USER BUT DID THEY SAY THEY ARE CREATING IT FOR SOMEONE ELSE?
			createNewUserAccount = chkForAnotherPerson.Checked;
		}

		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		string firstname = string.Empty;
		string lastname = string.Empty;
		string username = string.Empty;
		string telephone = string.Empty;

		string password = string.Empty;

		string eventId = hidEventId.Value;
		string housingId = hidHousingId.Value;
		string recoveryStageId = hidRecoveryStage.Value;

		Guid EventId = Guid.Empty;
		Guid HousingId = Guid.Empty;
		Guid createdUserId = Guid.Empty;
		Guid RecoveryStageId = Guid.Empty;
		bool createdUserAddSuccess = true;

		telephone = txtPhonenumber.Value;
		firstname = txtFirstname.Value;
		lastname = txtLastname.Value;
		email = txtEmailAddress.Value;

		if (createNewUserAccount)
		{
			username = txtEmailAddress.Value;
			password = GenerateAlphaNumericPassword();

			//Create a new account for this person because they are not signed in or they have indicated they are creating this ticket for someone else.
			MembershipCreateStatus status;
			MembershipUser createdUser = Membership.CreateUser(username, password, email, "What is your last name?", txtLastname.Value, true, out status);
		
			if (createdUser == null)
			{
				lblErrorMessage.Text = GetErrorMessage(status);
				lblErrorMessage.Visible = true;
				createdUserAddSuccess = false;
			}
			else
			{
				//CREATE USER PROFILE FOR NEW USER

				createdUserId = new Guid(createdUser.ProviderUserKey.ToString()); //Get the newly added users new userId
				if (!User.Identity.IsAuthenticated)
				{
					//User is not signed in, assign to userId.
					userId = createdUserId;
				}
				Profile profile = new Profile();
				profile.Firstname = firstname;
				profile.Lastname = lastname;
				profile.PhoneNumber = telephone;
				profile.ProfileId = createdUserId; //Just making the profile Id the same as the userId
				profile.UserId = createdUserId;
				profile.VettingComplete = false;
				profile.ReceiveEmailNotifications = true;
				profile.ReceiveSMSNotifications = true;
				dc.Profiles.InsertOnSubmit(profile);
				dc.SubmitChanges();

				profileNumber = profile.ProfileNumber.ToString();

				Roles.AddUserToRole(username, "Survivor");
				Roles.AddUserToRole(username, "Member");
				createdUserAddSuccess = true;
			}
		}
		else
		{
			//EXISTING USER IS CREATING TICKET
			var user = System.Web.Security.Membership.GetUser();
			if (user != null)
			{
				email = user.Email;
			}

			var profile = (from p in dc.Profiles
						  where p.UserId == userId
						  select p).SingleOrDefault();

			profileNumber = profile.ProfileNumber.ToString();
			password = String.Empty;
			username = System.Web.Security.Membership.GetUser().UserName;
			createdUserId = userId;
			createdUserAddSuccess = true;
			if(!Roles.IsUserInRole("Survivor"))
			{
				Roles.AddUserToRole(username, "Survivor");
			}
		}

		//USER ACCOUNTS HANDLEDW, CONTINUE WITH HELP REQUEST TICKET CREATION.
		if (createdUserAddSuccess)
		{
			//CREATE HELP TICKET
			Help help = new Help();
			if(!String.IsNullOrEmpty(eventId))
			{ 
				help.EventId = new Guid(eventId);
			}
			help.UserId = createdUserId;
			help.Description = txtDescription.Text;
			help.IsActive = true;
			help.CreatedOn = DateTime.Now;
			help.IsUrgent = false;
			help.IsPublic = false;
			help.HelpId = Guid.NewGuid();
			dc.Helps.InsertOnSubmit(help);
			dc.SubmitChanges();

			helpId = help.HelpId;
			ticketNumber = help.HelpNumber.ToString();

			//what kind of relationship between the users
			Guid userUserRelationshipId = new Guid(System.Configuration.ConfigurationManager.AppSettings["userUserRelationshipId"]);

			//Create a relationship between the helper and the recipient.
			UserUser userUser = new UserUser();
			userUser.UserUserId = Guid.NewGuid();
			userUser.AcceptedOn = DateTime.Now;
			userUser.IsActive = true;
			userUser.HelpId = helpId;
			userUser.RequestedOn = DateTime.Now;
			userUser.AcceptingUserId = createdUserId;//Survivor
			userUser.RequestingUserId = userId;//HELPER
			userUser.UserUserRelationshipId = userUserRelationshipId;//RELATIONSHIP TYPE 
			dc.UserUsers.InsertOnSubmit(userUser);
			dc.SubmitChanges();
			//userUser is the relationship between the survivor and the Case Manager.
			//userEvent is the relationship between the survivor and the event.

			//Get a list of suvivorId's that belong to this case manager
			//Then use that list to find out which ones are in the userEvent table using the suviviorId
			//Join on userUser and userEvent

			

			if(associateTicketWithOrganization)
			{
				OrganizationHelp organizationHelp = new OrganizationHelp();
				organizationHelp.OrganizationHelpId = Guid.NewGuid();
				organizationHelp.HelpId = helpId;
				organizationHelp.CreatedOn = DateTime.Now;
				organizationHelp.CreatedBy = createdUserId;
				organizationHelp.OrganizationId = new Guid(organizationId);
				dc.OrganizationHelps.InsertOnSubmit(organizationHelp);
				dc.SubmitChanges();

				////Associate with an organization.
				//var UserOrganization = (from uo in dc.UserOrganizations
				//						where uo.IsPrimary == true &&
				//						uo.UserId == new Guid(Membership.GetUser().ProviderUserKey.ToString())
				//						select uo).Take(1).SingleOrDefault();

				//OrganizationCase organizationCase = new OrganizationCase();
				//organizationCase.OrganizationId = new Guid(organizationId);
				//organizationCase.UserId = createdUserId;
				//organizationCase.CreatedBy = new Guid(Membership.GetUser().ProviderUserKey.ToString());
				//organizationCase.CreatedOn = DateTime.Now;
				//organizationCase.IsActive = true;
				//dc.OrganizationCases.InsertOnSubmit(organizationCase);
				//dc.SubmitChanges();
			}

			if (!String.IsNullOrEmpty(eventId))
			{
				EventId = new Guid(eventId);

				UserEvent userEvent = new UserEvent();
				userEvent.EventId = EventId;
				userEvent.HelpId = helpId;
				userEvent.UserId = createdUserId;
				userEvent.UserEventId = Guid.NewGuid();
				userEvent.CreatedBy = userId;
				userEvent.CreatedOn = DateTime.Now;
				dc.UserEvents.InsertOnSubmit(userEvent);
				dc.SubmitChanges();
			}

			if (!String.IsNullOrEmpty(housingId))
			{
				HousingId = new Guid(housingId);

				UserHousing userHousing = new UserHousing();
				userHousing.CreatedBy = userId;
				userHousing.CreatedOn = DateTime.Now;
				userHousing.HelpId = helpId;
				userHousing.HousingId = HousingId;
				userHousing.UserHousingId = Guid.NewGuid();
				userHousing.UserId = createdUserId;
				dc.UserHousings.InsertOnSubmit(userHousing);
				dc.SubmitChanges();
			}

			if (!String.IsNullOrEmpty(recoveryStageId))
			{
				string rebuildProgressSliderId = ConfigurationManager.AppSettings["rebuildProgressSliderId"].ToString();
				RecoveryStageId = new Guid(recoveryStageId);

				UserSliderTick userSliderTick = new UserSliderTick();
				userSliderTick.CreatedOn = DateTime.Now;
				userSliderTick.HelpId = helpId;
				userSliderTick.SliderId = new Guid(rebuildProgressSliderId);
				userSliderTick.SliderTickId = RecoveryStageId;
				userSliderTick.SurvivorId = createdUserId;
				userSliderTick.UserId = userId;
				userSliderTick.UserSliderTickId = Guid.NewGuid();
				dc.UserSliderTicks.InsertOnSubmit(userSliderTick);
				dc.SubmitChanges();
			}

			foreach (ListItem listItem in ddlQualifiers.Items)
			{
				if (listItem.Selected == true)
				{
					Guid qualifierId = new Guid(listItem.Value);

					UserQualifier userQualifier = new UserQualifier();
					userQualifier.QualifierId = qualifierId;
					userQualifier.HelpId = helpId;
					userQualifier.UserId = createdUserId;
					userQualifier.UserQualifierId = Guid.NewGuid();
					dc.UserQualifiers.InsertOnSubmit(userQualifier);
					dc.SubmitChanges();
				}
			}

			foreach (ListItem listItem in ddlBasicNeeds.Items)
			{
				if (listItem.Selected == true)
				{
					Guid basicNeedId = new Guid(listItem.Value);

					UserBasicNeed userBasicNeed = new UserBasicNeed();
					userBasicNeed.RebuildStatusId = basicNeedId;
					userBasicNeed.HelpId = helpId;
					userBasicNeed.UserId = createdUserId;
					userBasicNeed.UserBasicNeedId = Guid.NewGuid();
					dc.UserBasicNeeds.InsertOnSubmit(userBasicNeed);
					dc.SubmitChanges();
				}
			}

			// Get team owner and team admins email addresses.
			string ccEmailList = string.Empty;
			Guid orgGuid;
			if (Guid.TryParse(organizationId, out orgGuid))
			{
				var organizationEmails = (from o in dc.Organizations
										  join uo in dc.UserOrganizations on o.OrganizationId equals uo.OrganizationId
										  join mu in dc.aspnet_Memberships on uo.UserId equals mu.UserId
										  join p in dc.Profiles on uo.UserId equals p.UserId
										  where o.OrganizationId == orgGuid
												&& uo.IsTeamAdministrator == true
										  select new { Email = mu.Email, Fullname = p.Firstname + " " + p.Lastname }).ToList();

				var caseManagerRoleId = (from r in dc.aspnet_Roles
										 where r.RoleName == "CaseManager"
										 select r.RoleId).FirstOrDefault();

				var caseManagers = (from uo in dc.UserOrganizations
									join ur in dc.aspnet_UsersInRoles on uo.UserId equals ur.UserId
									join mu in dc.aspnet_Memberships on uo.UserId equals mu.UserId
									join p in dc.Profiles on uo.UserId equals p.UserId
									where uo.OrganizationId == orgGuid
										  && ur.RoleId == caseManagerRoleId
										  && mu.IsApproved == true
										  && mu.IsLockedOut == false
									select new { Email = mu.Email, Fullname = p.Firstname + " " + p.Lastname }).ToList();

				var allEmails = organizationEmails
								.Concat(caseManagers)
								.Where(x => !string.IsNullOrWhiteSpace(x.Email))
								.GroupBy(x => x.Email.ToLower())
								.Select(g => g.First());

				var ccList = new List<string>();
				foreach (var entry in allEmails)
				{
					var name = (entry.Fullname ?? "").Trim();
					var _email = entry.Email.Trim();
					ccList.Add(string.Format("{0} <{1}>", name, _email));
				}

				ccEmailList = string.Join(", ", ccList);
			}


			//Send email to new ticket creator.
			ListDictionary ldEmailBodyReplacements = new ListDictionary();
			ldEmailBodyReplacements.Add("<% RecipientsName %>", firstname);
			ldEmailBodyReplacements.Add("<% TicketNumber %>", ticketNumber);
			ldEmailBodyReplacements.Add("<% Username %>", email);
			ldEmailBodyReplacements.Add("<% Password %>", password);
			string emailFrom = ConfigurationManager.AppSettings["emailFrom"].ToString();
			string emailFromDisplayName = ConfigurationManager.AppSettings["emailFromDisplayName"].ToString();
			string emailError = string.Empty;

			Tools.SendEmail(
				string.Empty,
				firstname + " Your Stability help request ticket #" + ticketNumber + " has been created.",
				ldEmailBodyReplacements,
				email,
				firstname,
				email,
				emailFrom,
				"~\\EmailTemplates\\CreateVictimAccount.html",
				out emailError,
				"robgaudet@groundforce.ngo",
				ccEmailList);

			Response.Redirect("/V1/AddLocation.aspx?ticketId=" + ticketNumber + "&userId=" + createdUserId);
		}
	}

	public void LoadHousing()
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

		var housing = from h in dc.Housings
					  orderby h.Housing1
					  select new { h };

		foreach (var houseType in housing)
		{
			housingDropDown = housingDropDown + "<li id=\"" + houseType.h.HousingId + "\"><a href=\"#\">" + houseType.h.Housing1 + "</a></li>" + Environment.NewLine;
		}
	}

	protected void LoadQualifiers()
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var qualifiers = from o in dc.RebuildStatus
						 where o.StatusType == 2
						 orderby o.Status
						 select o;

		ddlQualifiers.DataSource = qualifiers;
		ddlQualifiers.DataBind();
		ddlQualifiers.Attributes.Add("multiple", "");
		ddlQualifiers.Attributes.Add("style", "width:100%;");
	}

	protected void LoadBasicNeeds()
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var qualifiers = from o in dc.RebuildStatus
						 where o.StatusType == 3
						 orderby o.Status
						 select o;

		ddlBasicNeeds.DataSource = qualifiers;
		ddlBasicNeeds.DataBind();
		ddlBasicNeeds.Attributes.Add("multiple", "");
		ddlBasicNeeds.Attributes.Add("style", "width:100%;");
	}
	protected void LoadRecoveryStages()
	{
		string recoveryStageId = ConfigurationManager.AppSettings["recoveryStageId"].ToString();

		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var recoveryStages = from s in dc.SliderTicks
							 where s.SliderId == new Guid(recoveryStageId)
							 orderby s.Tick
							 select s;

		foreach (var recoveryStage in recoveryStages)
		{
			recoveryDropDown = recoveryDropDown + "<li id=\"" + recoveryStage.SliderTickId + "\"><a href=\"#\">" + recoveryStage.Lable + "</a></li>" + Environment.NewLine;
		}
	}

	public void LoadDisasters()
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var disasters = from d in dc.Events
						where d.IsActive == true
						orderby d.BeginDate descending
						select new { d };

		int idNumber = 0;
		foreach (var disaster in disasters)
		{
			string disasterDate = String.Format("{0:Y}", disaster.d.BeginDate);
			disasterDropDown = disasterDropDown + "<li id=\"" + disaster.d.EventId + "\"><a href=\"#\">" + disaster.d.Name + " - " + disasterDate + "</a></li>" + Environment.NewLine;
			idNumber = idNumber + 1;
		}
		if (!String.IsNullOrEmpty(eventId))
		{
			//Hide the Dropdown and show the selected disaster
			var disaster = (from d in dc.Events
							where d.EventId == new Guid(eventId)
							orderby d.BeginDate descending
							select new { d }).SingleOrDefault();

			string disasterDate = String.Format("{0:Y}", disaster.d.BeginDate);
			preselectedDisasterJQuery = "$(\"#btn-dropdown.disasterEvent\").html('" + disaster.d.Name + " - " + disasterDate + "');";
			hidEventId.Value = eventId;

			var eventDetails = (from ev in dc.Events
								where ev.EventId == new Guid(eventId)
								select ev).SingleOrDefault();

			if (eventDetails != null)
			{
				litEventName.Text = "Add " + eventDetails.Name + "Disaster Survivor";
			}
		}
	}
	public static string GenerateAlphaNumericPassword()
	{
		var letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
		var numbers = "0123456789";
		var random = new Random();

		var chars = new char[6];

		// First 3 characters: letters
		for (int i = 0; i < 3; i++)
		{
			chars[i] = letters[random.Next(letters.Length)];
		}

		// Last 3 characters: numbers
		for (int i = 3; i < 6; i++)
		{
			chars[i] = numbers[random.Next(numbers.Length)];
		}

		return new string(chars);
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