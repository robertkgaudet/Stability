using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_NonProfit_LocationsMapping : BaseWebForm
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
    public bool isOwner = false;
	public string preselectedStates = string.Empty;
	public string preselectedCounties = string.Empty;
	protected void Page_Load(object sender, EventArgs e)
	{
		ucTeamFooter.PageName = "locationsMappingPage";
		ucTeamHeader.PageName = "Location Mapping";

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
							select new { o.Name, o.LogoSquare, o.RespondToTickets, o.HideTeamList, o.Description, o.Logo, o.CoverImage, o.URLFriendlyName,o.EnableTeamMemberVerification }).SingleOrDefault();

        string squareLogo = "/V1/Images/Logo-Placeholder.png";
        if (organization != null)
		{
			if (!string.IsNullOrEmpty(organization.CoverImage ))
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

		if (!IsPostBack)
		{
			LoadStates(new Guid(organizationId)); // Load pre-selected states
			LoadPreselectedCounties(new Guid(organizationId)); // Load pre-selected counties
			LoadUpdatedCounties(new Guid(organizationId)); // Load pre-selected counties
		}
		else
		{
		}
	}

	private void LoadUpdatedCounties(Guid organizationId)
	{
		using (var context = new CrowdReliefDBDataContext())
		{
			// Fetch the updated list of counties and states
			var updatedCounties = (from ol in context.OrganizationLocations
								   join c in context.Counties on ol.CountyId equals c.CountyId
								   join s in context.USStates on c.StateId equals s.StatesId
								   where ol.OrganizationId == organizationId
								   select new { CountyName = c.Name, StateName = s.Name })
								   .OrderBy(cs => cs.StateName)
								   .ThenBy(cs => cs.CountyName)
								   .ToList();

			// Check if there are any results
			if (updatedCounties.Any())
			{
				// Format the counties and states into styled divs
				litUpdatedCounties.Text = string.Join("", updatedCounties.Select(cs =>
					string.Format("<div class='county-state-box'>{0}, {1}</div>", HttpUtility.HtmlEncode(cs.CountyName), HttpUtility.HtmlEncode(cs.StateName))));
			}
			else
			{
				// If no data, display a message
				litUpdatedCounties.Text = "<div class='county-state-box'>No counties or states found.</div>";
			}
		}
	}

	[System.Web.Services.WebMethod]
	public static List<object> LoadCounties(List<Guid> stateIds)
	{
		using (var context = new CrowdReliefDBDataContext())
		{
			var counties = (from c in context.Counties
							join s in context.USStates on c.StateId equals s.StatesId
							where stateIds.Contains(c.StateId.Value)
							orderby s.Name, c.Name
							select new
							{
								c.CountyId,
								c.Name,
								StateName = s.Name // Fetch state name explicitly
							}).ToList();

			// Return counties with state name appended
			return counties.Select(c => (object)new
			{
				c.CountyId,
				Name = string.Format("{0}, {1}", c.Name, c.StateName) // Use string.Format for C# 5 compatibility
			}).ToList();
		}
	}

	private void LoadStates(Guid organizationId)
	{
		using (var context = new CrowdReliefDBDataContext())
		{
			// Fetch all states
			var allStates = context.USStates.OrderBy(s => s.Name).Select(s => new { s.StatesId, s.Name }).ToList();

			// Fetch pre-selected states based on OrganizationLocation
			var preselectedStateIds = context.OrganizationLocations
				.Where(ol => ol.OrganizationId == organizationId)
				.Select(ol => ol.County.StateId)
				.Distinct()
				.ToList();

			// Bind states to the ListBox
			ddlStates.DataSource = allStates;
			ddlStates.DataValueField = "StatesId"; // Use the correct property name
			ddlStates.DataTextField = "Name";
			ddlStates.DataBind();

			// Pre-select states
			preselectedStates = string.Join(",", preselectedStateIds.Select(id => "'" + id.ToString() + "'"));
		}
	}

	private void LoadPreselectedCounties(Guid organizationId)
	{
		using (var context = new CrowdReliefDBDataContext())
		{
			// Fetch CountyIds associated with the organization
			var preselectedCountyIds = context.OrganizationLocations
				.Where(ol => ol.OrganizationId == organizationId)
				.Select(ol => ol.CountyId)
				.ToList();

			// Convert the list of CountyIds to a comma-separated string for use in JavaScript
			preselectedCounties = string.Join(",", preselectedCountyIds.Select(id => "'" + id.ToString() + "'"));
		}
	}


	private string GetSelectedStates(Guid organizationId)
	{
		using (var context = new CrowdReliefDBDataContext())
		{
			// Explicitly join OrganizationLocation, County, and State tables
			var stateNames = (from ol in context.OrganizationLocations
							  join c in context.Counties on ol.CountyId equals c.CountyId
							  join s in context.USStates on c.StateId equals s.StatesId
							  where ol.OrganizationId == organizationId
							  select s.Name)
							  .Distinct()
							  .OrderBy(name => name)
							  .ToList();

			// Return a comma-separated list of state names
			return string.Join(", ", stateNames);
		}
	}
	protected void btnSubmit_Click(object sender, EventArgs e)
	{
		// Retrieve the selected county IDs from the form
		var selectedCountyIds = Request.Form.GetValues("countyCheckbox");
		var selectedCountyGuids = selectedCountyIds != null
			? selectedCountyIds.Select(id => new Guid(id)).ToList()
			: new List<Guid>();

		using (var context = new CrowdReliefDBDataContext())
		{
			// Parse the organizationId
			Guid orgId = new Guid(organizationId);

			// Fetch existing entries for the organization
			var existingLocations = context.OrganizationLocations
				.Where(ol => ol.OrganizationId == orgId)
				.ToList();

			// Identify entries to remove (counties that are no longer selected)
			var locationsToRemove = existingLocations
				.Where(ol => !selectedCountyGuids.Contains(ol.CountyId))
				.ToList();

			// Remove the unselected counties
			if (locationsToRemove.Any())
			{
				context.OrganizationLocations.DeleteAllOnSubmit(locationsToRemove);
			}

			// Prepare new entries, skipping duplicates
			var newLocations = new List<OrganizationLocation>();
			foreach (var countyId in selectedCountyGuids)
			{
				// Check if the combination of OrganizationId and CountyId already exists
				bool exists = existingLocations.Any(ol => ol.CountyId == countyId);
				if (!exists)
				{
					newLocations.Add(new OrganizationLocation
					{
						OrganizationLocationId = Guid.NewGuid(), // Generate a new GUID for the primary key
						OrganizationId = orgId,
						CountyId = countyId,
						CreatedOn = DateTime.UtcNow, // Set the CreatedOn date to the current UTC time
						IsActive = true // Set IsActive to true
					});
				}
			}

			// Insert new entries if any
			if (newLocations.Any())
			{
				context.OrganizationLocations.InsertAllOnSubmit(newLocations);
			}

			// Submit changes to the database
			context.SubmitChanges();

			// Fetch the updated list of states
			string updatedStates = GetSelectedStates(orgId);

			// Store the updated states in a hidden field or directly update the UI
			//litUpdatedCounties.Value = updatedStates; // Use a hidden field to pass the value to the front-end
		}

		// Redirect to refresh the page
		Response.Redirect(Request.RawUrl);
	}
}