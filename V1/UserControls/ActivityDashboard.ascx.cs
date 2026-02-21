using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_UserControls_ActivityDashboard : System.Web.UI.UserControl
{
	protected string AvailabilityByDateJson = "{}";
	protected string organizationId = string.Empty;
	protected string organizationEventId = string.Empty;
	protected string deploymentBeginEndDates = string.Empty;
	public string date = string.Empty;
	public string formattedDate = " - Choose Date";

	protected void Page_Load(object sender, EventArgs e)
	{
		date = HttpContext.Current.Request["date"];
		deploymentBeginEndDates = LoadDeploymentBeginDates(organizationId);

		if (!String.IsNullOrEmpty(date))
		{
			formattedDate = " - " + DateTime.Parse(date).ToLongDateString();
			organizationEventId = HttpContext.Current.Request["organizationEventId"];

			if (!String.IsNullOrEmpty(organizationEventId) && !CheckOrganizationEventsOnDate(organizationId, Convert.ToDateTime(date)))
			{
				Response.Redirect(GetUrlWithoutOrganizationEventId());
			}

			divDeploymentDate.Visible = true;
			divDeploymentDate.InnerHtml = Convert.ToDateTime(date).ToLongDateString();
		}

		var result = GetAvailabilityCountsByDate(new Guid(organizationId));
		var serializer = new JavaScriptSerializer();
		AvailabilityByDateJson = serializer.Serialize(result);
	}
	private string LoadDeploymentBeginDates(string organizationId)
	{
		string returnValue = "const dateRanges = \"\";";

		using (var dc = new CrowdReliefDBDataContext())
		{
			// Query the OrganizationEvent table for deployments related to the provided organizationId
			var deploymentDates = (from oe in dc.OrganizationEvents
								   where oe.OrganizationId == new Guid(organizationId)
								   orderby oe.BeginDate
								   select new
								   {
									   Start = oe.BeginDate,
									   End = oe.EndDate
								   }).ToList();

			// Format the results into a JavaScript-compatible string
			if (deploymentDates.Any())
			{
				// Filter out any records with missing Start or End dates
				var validDeploymentDates = deploymentDates
					.Where(d => d.Start.HasValue && d.End.HasValue)
					.ToList();

				if (validDeploymentDates.Any())
				{
					var dateRanges = validDeploymentDates.Select(d =>
						string.Format("{{ start: new Date('{0:yyyy-MM-dd}'), end: new Date('{1:yyyy-MM-dd}') }}", d.Start.Value, d.End.Value));

					returnValue = string.Format("const dateRanges = [{0}];", string.Join(", ", dateRanges));
					pnlReports.Visible = true;
				}
				else
				{
					//pnlReports.Visible = false;
				}
			}
			else
			{
				//pnlReports.Visible = false;
			}
		}

		// Assign the result to the deploymentBeginEndDates field
		deploymentBeginEndDates = returnValue;

		return returnValue;
	}

	private bool CheckOrganizationEventsOnDate(string organizationId, DateTime deploymentDate)
	{
		bool returnValue = false;
		using (var dc = new CrowdReliefDBDataContext())
		{
			//Check if there is an organization event on this date, not, remove the organizationId from the qs and refresh the page.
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

			if (organizationEvents.Count > 0)
			{
				returnValue = true;
			}
		}
		return returnValue;
	}

	private string GetUrlWithoutOrganizationEventId()
	{
		// Get the current RawUrl (browser-visible URL)
		string rawUrl = HttpContext.Current.Request.RawUrl;

		// Parse the URL into its path and query string
		Uri currentUri = new Uri(HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + rawUrl);

		// Parse the query string
		var queryString = HttpUtility.ParseQueryString(currentUri.Query);

		// Remove the organizationEventId parameter if it exists
		queryString.Remove("organizationEventId");

		// Rebuild the URL without the organizationEventId parameter
		UriBuilder uriBuilder = new UriBuilder(currentUri)
		{
			Query = queryString.ToString()
		};

		return uriBuilder.Uri.PathAndQuery; // Return the rewritten path and query
	}

	private Dictionary<string, int> GetAvailabilityCountsByDate(Guid organizationId)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			var availability = (from ua in dc.UserAvailableDates
								join uo in dc.UserOrganizations
								on ua.UserId equals uo.UserId
								where uo.OrganizationId == organizationId
								group ua by ua.DateAvailable into g
								select new
								{
									Date = g.Key,
									Count = g.Count()
								})
								.ToList();

			if(availability.Count() == 0)
			{
				pnlReports.Visible = false;
			}
			return availability.ToDictionary(
				x => x.Date.ToString("yyyy-MM-dd"),
				x => x.Count
			);
		}
	}
	public string OrganizationId
	{
		get { return organizationId; }
		set { organizationId = value; }
	}
}