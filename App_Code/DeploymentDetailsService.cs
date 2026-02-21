using System;
using System.Collections.Generic;
using System.Linq;

public class DeploymentDetailsService
{
	public DeploymentDetails GetDeploymentDetails(
		Guid		organizationId,
		Guid		organizationEventId,
		DateTime?	todaysDate = null,
		DateTime?	beginDate = null,
		DateTime?	endDate = null,
		Guid?		deploymentId = null)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			// Filter deployments based on the provided parameters
			var deploymentsQuery = from oe in dc.OrganizationEvents
								   join org in dc.Organizations on oe.OrganizationId equals org.OrganizationId
								   join ev in dc.Events on oe.EventId equals ev.EventId
								   join et in dc.EventTypes on ev.EventTypeId equals et.EventTypeId
								   where oe.OrganizationId == organizationId 
								   && oe.OrganizationEventId == organizationEventId
								   select new
								   {
									   oe,
									   org,
									   ev,
									   DisasterType = et.Name
								   };

			if (todaysDate.HasValue)
			{
				// Today
				deploymentsQuery = deploymentsQuery.Where(d => d.oe.BeginDate <= todaysDate && d.oe.EndDate >= todaysDate);
			}
			else if (beginDate.HasValue && endDate.HasValue)
			{
				// Begin and end date range
				deploymentsQuery = deploymentsQuery.Where(d => d.oe.BeginDate >= beginDate && d.oe.EndDate <= endDate);
			}

			if (deploymentId.HasValue)
			{
				// Specific deployment ID
				deploymentsQuery = deploymentsQuery.Where(d => d.oe.OrganizationEventId == deploymentId);
			}

			var deploymentData = deploymentsQuery.FirstOrDefault();

			if (deploymentData == null)
			{
				return null;
			}

			// Populate DeploymentDetails
			var deploymentDetails = new DeploymentDetails
			{
				CurrentDeploymentDate = todaysDate,
				DeploymentBeginDate = deploymentData.oe.BeginDate,
				DeploymentEndDate = deploymentData.oe.EndDate,
				OrganizationName = deploymentData.org.Name,
				DeploymentStatus = Convert.ToBoolean(deploymentData.oe.IsActive) ? "Active" : "Inactive",
				DeploymentName = deploymentData.oe.CampaignName,
				Location = GetDeploymentLocation(dc, deploymentData.oe),
//				ElderlyPopulationByZip = GetElderlyPopulationByZip(dc, deploymentData.oe),
				DisasterName = deploymentData.ev.Name,
				DisasterType = deploymentData.DisasterType,
				CurrentDaysDeployed = (deploymentData.oe.BeginDate.HasValue)
					? ((todaysDate.HasValue && todaysDate.Value <= (deploymentData.oe.EndDate ?? DateTime.Today))
						? (todaysDate.Value - deploymentData.oe.BeginDate.Value).Days
						: ((deploymentData.oe.EndDate ?? DateTime.Today) - deploymentData.oe.BeginDate.Value).Days)
					: 0,
				TotalDaysDeployed = (deploymentData.oe.BeginDate.HasValue)
					? ((deploymentData.oe.EndDate ?? DateTime.Today) - deploymentData.oe.BeginDate.Value).Days
					: 0,
				Volunteers = GetVolunteerDetails(dc, deploymentData.oe, Convert.ToDateTime(todaysDate)),
				Tickets = GetTicketDetails(dc, deploymentData.oe),
//				DonatedGoods = GetDonatedGoodsDetails(dc, deploymentData.oe),
				OverallImpact = GetOverallImpactDetails(dc, deploymentData.oe)
			};

			return deploymentDetails;
		}
	}

	private DeploymentDetails.DeploymentLocation GetDeploymentLocation(CrowdReliefDBDataContext dc, OrganizationEvent oe)
	{
		var location = (from a in dc.Addresses
						where a.AddressId == oe.AddressId
						select new DeploymentDetails.DeploymentLocation
						{
							StreetAddress = a.Address1,
							City = a.City,
							State = a.State,
							Zip = a.Zip,
							LatLong = string.Format("{0},{1}", a.Latitude, a.Longitude),
							County = a.County
						}).FirstOrDefault();

		return location;
	}

	private DeploymentDetails.VolunteerDetails GetVolunteerDetails(CrowdReliefDBDataContext dc, OrganizationEvent oe, DateTime currentDay)
	{
		//Volunteers who track time. //For Deployment
		//Volunteers who claim a role. //For Deployment
		//Volunteers who show up for that role. //For Deployment
		//Volunteers who said they are generally available. //No deployment needed

		// Query to fetch volunteer details
		//FOR ROLES
		var volunteerDetails = (from uoep in dc.ClaimedPositions
								join oep in dc.OpenPositions on uoep.OrganizationEventPositionId equals oep.OrganizationEventPositionId
								where oep.OrganizationEventId == oe.OrganizationEventId
								select new
								{
									uoep,
									oep
								}).ToList();

		// Calculate total deployed volunteers
		int totalDeployedVolunteers = volunteerDetails.Count;

		// Calculate total volunteers today
		int totalVolunteersToday = volunteerDetails.Count(v => v.oep.DeploymentDate.HasValue 
															&& v.oep.DeploymentDate.Value.Date == currentDay.Date);

		// Calculate total hours today
		//double totalHoursToday = (from ts in dc.Timesheets
		//						  join uoe in dc.UserOrganizationEvents on ts.UserOrganizationEventId equals uoe.UserOrganizationEventId
		//						  where uoe.UserOrganizationEventId == oe.OrganizationEventId
		//								&& ts.TimeIn.Date == currentDay.Date // Use the passed-in date
		//							select (ts.TimeOut.HasValue ? (ts.TimeOut.Value - ts.TimeIn).TotalMinutes : (currentDay.AddHours(6) - ts.TimeIn).TotalMinutes) / 60.0)
		//							.AsEnumerable() // Switch to in-memory processing
		//							.DefaultIfEmpty(0.0) // Provide a default value for empty sequences
		//							.Sum();

		//// Calculate total hours of all deployed volunteers
		//int totalHoursOfDeployedVolunteers = (int)Math.Round((from ts in dc.Timesheets
		//										 join uoe in dc.UserOrganizationEvents on ts.UserOrganizationEventId equals uoe.UserOrganizationEventId
		//										 where uoe.OrganizationEventId == oe.OrganizationEventId
		//										 select new
		//										 {
		//											 Hours = (ts.TimeOut.HasValue
		//													 ? (ts.TimeOut.Value - ts.TimeIn).TotalMinutes
		//													 : (DateTime.Today.AddHours(6) - ts.TimeIn).TotalMinutes) / 60.0
		//										 }).Sum(x => x.Hours));

		int totalHoursOfDeployedVolunteers = (int)Math.Round((from ts in dc.Timesheets
															  join uoe in dc.UserOrganizationEvents on ts.UserOrganizationEventId equals uoe.UserOrganizationEventId
															  where uoe.OrganizationEventId == oe.OrganizationEventId
															  select (ts.TimeOut.HasValue
																	  ? (ts.TimeOut.Value - ts.TimeIn).TotalMinutes
																	  : (DateTime.Today.AddHours(6) - ts.TimeIn).TotalMinutes) / 60.0
															 ).AsEnumerable() // Switch to in-memory processing
															 .DefaultIfEmpty(0.0) // Provide a default value for empty sequences
															 .Sum());

		// Placeholder for total impact calculations
		int totalImpactToday = 0; // Replace with actual calculation logic if available
		int totalImpactOfDeployment = 0; // Replace with actual calculation logic if available

		// Return the populated VolunteerDetails object
		return new DeploymentDetails.VolunteerDetails
		{
			TotalVolunteersToday = totalVolunteersToday,
//			TotalHoursToday = (int)totalHoursToday, // Convert to int for consistency
			TotalImpactToday = totalImpactToday,
			TotalDeployedVolunteers = totalDeployedVolunteers,
			TotalHoursOfDeployedVolunteers = totalHoursOfDeployedVolunteers,
			TotalImpactOfDeployment = totalImpactOfDeployment
		};
	}

	private DeploymentDetails.TicketDetails GetTicketDetails(CrowdReliefDBDataContext dc, OrganizationEvent oe)
	{
		// Query to fetch help tickets associated with the event and within the deployment date range
		var helpTickets = from h in dc.Helps
						  join oh in dc.OrganizationHelps on h.HelpId equals oh.HelpId into orgHelpGroup
						  from oh in orgHelpGroup.DefaultIfEmpty() // Left join to include tickets not yet associated with an organization
						  where h.EventId == oe.EventId
								&& h.CreatedOn >= oe.BeginDate
								&& h.CreatedOn <= oe.EndDate
						  select new
						  {
							  h.HelpId,
							  h.CreatedOn,
							  h.IsActive,
							  h.IsUrgent,
							  IsAssignedToOrganization = oh.OrganizationId != null
						  };

		// Calculate ticket details
		int totalTickets = helpTickets.Count();
		int totalTicketsOpenedToday = helpTickets.Count(h => h.CreatedOn.Date == DateTime.Today);
		int totalTicketsClosed = helpTickets.Count(h => !h.IsActive);
		int totalTicketsOpen = helpTickets.Count(h => h.IsActive);
		int totalTicketsOnDeck = helpTickets.Count(h => h.IsActive && !h.IsAssignedToOrganization);
		int totalTicketsOnHold = 0; // Placeholder for additional logic if needed

		// Return the populated TicketDetails object
		return new DeploymentDetails.TicketDetails
		{
			TotalTickets = totalTickets,
			TotalTicketsOpenedToday = totalTicketsOpenedToday,
			TotalTicketsClosedToday = 0, // Placeholder for additional logic if needed
			TotalTicketsOpen = totalTicketsOpen,
			TotalTicketsClosed = totalTicketsClosed,
			TotalTicketsOnDeck = totalTicketsOnDeck,
			TotalTicketsOnHold = totalTicketsOnHold
		};
	}

	//private DeploymentDetails.DonatedGoodsDetails GetDonatedGoodsDetails(CrowdReliefDBDataContext dc, OrganizationEvent oe)
	//{
	//	// Example query to fetch donated goods details
	//	return new DeploymentDetails.DonatedGoodsDetails
	//	{
	//		TotalPounds = dc.DonatedGoods.Where(dg => dg.OrganizationEventId == oe.OrganizationEventId).Sum(dg => dg.Weight),
	//		TotalValue = dc.DonatedGoods.Where(dg => dg.OrganizationEventId == oe.OrganizationEventId).Sum(dg => dg.Value),
	//		TotalDonations = dc.DonatedGoods.Count(dg => dg.OrganizationEventId == oe.OrganizationEventId)
	//	};
	//}

	//private Dictionary<string, int> GetElderlyPopulationByZip(CrowdReliefDBDataContext dc, OrganizationEvent oe)
	//{
	//	// Example query to fetch elderly population by zip
	//	return (from ep in dc.ElderlyPopulations
	//			where ep.CountyId == oe.StagingCountyId
	//			group ep by ep.Zip into g
	//			select new
	//			{
	//				Zip = g.Key,
	//				Count = g.Sum(ep => ep.Population)
	//			}).ToDictionary(x => x.Zip, x => x.Count);
	//}

	private DeploymentDetails.OverallImpactDetails GetOverallImpactDetails(CrowdReliefDBDataContext dc, OrganizationEvent oe)
	{
		// Example query to fetch overall impact details
		return new DeploymentDetails.OverallImpactDetails
		{
			TotalOverallImpactToday = 0, // Placeholder
			TotalOverallDeployedImpact = 0 // Placeholder
		};
	}
}