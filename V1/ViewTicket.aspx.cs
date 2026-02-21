using SendGrid.Helpers.Mail;
using System;
using System.Activities.Expressions;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Twilio.Types;

public partial class V1_ViewTicket : Page
{
	public string googlePlacesId = string.Empty;
	public string mapDomain = ConfigurationManager.AppSettings["mapDomain"].ToString();
	public string mapApiKey = ConfigurationManager.AppSettings["mapApiKey"].ToString();

	protected void Page_Load(object sender, EventArgs e)
	{
		if (!IsPostBack)
		{
			//USE CHAT GPT TO PROVIDE INSTANT FEEDBACK.
			//Combine the Ticket Request Details with user skills,
			//groups, equipment, local emergency manager information into the view ticket page.
			LoadTicketDetails();
		}
	}

	private void LoadTicketAddress(string userId)
	{

		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
		{
			var addressResult = (from a in dc.Addresses
						  join pa in dc.ProfileAddresses on a.AddressId equals pa.AddressId
						  where pa.Profile.UserId == new Guid(userId)
						  select new { a.GooglePlaceId, a.State, a.Address1, a.CountyId, a.City, a.Address2, a.Zip}).FirstOrDefault();

			if(addressResult == null)
			{
				// Handle case where ticket is not found
				litEventName.Text = "Address not found.";
				return;
			}

			var address = addressResult.Address1 + ", " + addressResult.City + ", " + addressResult.State + " " + addressResult.Zip;
			var googleMapsUrl = "https://www.google.com/maps/search/?api=1&query=" + HttpUtility.UrlEncode(address);
			googlePlacesId = addressResult.GooglePlaceId;

			litAddress.Text = "<a href='" + googleMapsUrl + "' target='_blank'>" + address + "</a>";

		}
	}

	private void LoadTicketDetails()
	{
		// Get helpId from query string
		string helpNumberString = Request.QueryString["ticketid"];
		litTicketNumber.Text = helpNumberString;
		int ticketNumber = 0;

		if (string.IsNullOrEmpty(helpNumberString) ||!int.TryParse(helpNumberString, out ticketNumber))
		{
			// Handle invalid or missing helpId
			litEventName.Text = "Invalid Ticket ID.";
			return;
		}

		// Fetch ticket details from the database
		using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
		{
			var ticket = (from h in dc.Helps
						  join e in dc.Events on h.EventId equals e.EventId into eventGroup
						  from e in eventGroup.DefaultIfEmpty() // Left join to Events
						  join uh in dc.UserHousings on h.HelpId equals uh.HelpId into housingGroup
						  from housing in housingGroup.DefaultIfEmpty()
						  join us in dc.UserSliderTicks on h.HelpId equals us.HelpId into recoveryGroup
						  from recovery in recoveryGroup.DefaultIfEmpty()
						  where h.HelpNumber == ticketNumber
						  select new
						  {
							  EventName = e != null ? e.Name : "No Event Associated", // Handle null Event
							  HelpId = h.HelpId,
							  UserId = h.UserId,
							  CreatedOn = h.CreatedOn,
							  DisasterName = e != null ? e.Name : "No Disaster Associated", // Handle null Event
							  Description = h.Description,
							  RecoveryStage = recovery != null ? recovery.SliderTick.Lable : null,
							  HousingSituation = housing != null ? housing.Housing.Housing1 : null,
							  Vulnerabilities = (from uq in dc.UserQualifiers
												 where uq.HelpId == h.HelpId
												 select uq.RebuildStatus.Status).ToArray(),
							  BasicNeeds = (from ubn in dc.UserBasicNeeds
											where ubn.HelpId == h.HelpId
											select ubn.RebuildStatus.Status).ToArray()
						  }).SingleOrDefault();

			if (ticket == null)
			{
				// Handle case where ticket is not found
				litEventName.Text = "Ticket not found.";
				return;
			}

			LoadTicketAddress(ticket.UserId.ToString());







			// Populate literals with ticket data
			litEventName.Text = ticket.EventName;
			litDescription.Text = ticket.Description;
			litRecoveryStage.Text = ticket.RecoveryStage ?? "N/A";
			litHousingSituation.Text = ticket.HousingSituation ?? "N/A";
			litVulnerabilities.Text = ticket.Vulnerabilities.Length > 0 ? string.Join(", ", ticket.Vulnerabilities) : "None";
			litBasicNeeds.Text = ticket.BasicNeeds.Length > 0 ? string.Join(", ", ticket.BasicNeeds) : "None";
			litDate.Text = ticket.CreatedOn.ToShortDateString();
			// Fetch organizations helping with the ticket from OrganizationHelp table
			var rawOrganizations = (from oh in dc.OrganizationHelps
								 join o in dc.Organizations on oh.OrganizationId equals o.OrganizationId
								 where oh.HelpId == ticket.HelpId
								 select new
								 {
									 o.Name,
									 o.Description,
									 o.LogoSquare,
									 o.URLFriendlyName
								 }).ToList();


			if (rawOrganizations != null)
			{
				var organizations = rawOrganizations.Select(o => new
				{
					o.Name,
					o.Description,
					LogoUrl = string.IsNullOrEmpty(o.LogoSquare) ? "/V1/Images/Logo-Placeholder.png" : "/site/Images/Logos/" + o.LogoSquare,
					o.URLFriendlyName
				}).ToList();
				// Generate HTML for organizations
				rptOrganizations.DataSource = organizations;
				rptOrganizations.DataBind();
			}
			else
			{
				// No organizations have offered to help
				litTeamName.Text = "Waiting on a team to accept your help ticket request.";
			}

			// Fetch personal information from Profile and aspnet_Membership tables using UserId
			var profile = (from p in dc.Profiles
						   join m in dc.aspnet_Memberships on p.UserId equals m.UserId
						   where p.UserId == ticket.UserId
						   select new
						   {
							   p.Firstname,
							   p.Lastname,
							   p.PhoneNumber,
							   Email = m.Email
						   }).SingleOrDefault();

			if (profile != null)
			{
				litFirstname.Text = profile.Firstname + " " + profile.Lastname;

				if(!String.IsNullOrEmpty(profile.PhoneNumber))
				{ 
					// Set phone hyperlink
					litPhonenumber.Text = profile.PhoneNumber;
					litPhonenumber.NavigateUrl = "tel:" + profile.PhoneNumber.Replace("(", "").Replace(")", "").Replace(" ", "").Replace("-", "");
				}

				if (!String.IsNullOrEmpty(profile.Email))
				{
					// Set email hyperlink
					litEmailAddress.Text = profile.Email;
					litEmailAddress.NavigateUrl = "mailto:" + profile.Email;
				}
			}
		}
	}
}