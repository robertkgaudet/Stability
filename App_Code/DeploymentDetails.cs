using System;
using System.Collections.Generic;

public class DeploymentDetails
{
	public DateTime? CurrentDeploymentDate { get; set; }
	public DateTime? DeploymentBeginDate { get; set; }
	public DateTime? DeploymentEndDate { get; set; }
	public string OrganizationName { get; set; }
	public string DeploymentStatus { get; set; }
	public string DeploymentName { get; set; }
	public DeploymentLocation Location { get; set; }
	public Dictionary<string, int> ElderlyPopulationByZip { get; set; }
	public string DisasterName { get; set; }
	public string DisasterType { get; set; }
	public int TotalDaysDeployed { get; set; }
	public int CurrentDaysDeployed { get; set; }
	public VolunteerDetails Volunteers { get; set; }
	public TicketDetails Tickets { get; set; }
	public DonatedGoodsDetails DonatedGoods { get; set; }
	public OverallImpactDetails OverallImpact { get; set; }

	public class DeploymentLocation
	{
		public string StreetAddress { get; set; }
		public string City { get; set; }
		public string State { get; set; }
		public string Zip { get; set; }
		public string LatLong { get; set; }
		public string County { get; set; }
	}

	public class VolunteerDetails
	{
		public int TotalVolunteersToday { get; set; }
		public int TotalHoursToday { get; set; }
		public int TotalImpactToday { get; set; }
		public int TotalDeployedVolunteers { get; set; }
		public int TotalHoursOfDeployedVolunteers { get; set; }
		public int TotalImpactOfDeployment { get; set; }
	}

	public class TicketDetails
	{
		public int TotalTickets { get; set; }
		public int TotalTicketsOpenedToday { get; set; }
		public int TotalTicketsClosedToday { get; set; }
		public int TotalTicketsOpen { get; set; }
		public int TotalTicketsClosed { get; set; }
		public int TotalTicketsOnDeck { get; set; }
		public int TotalTicketsOnHold { get; set; }
	}

	public class DonatedGoodsDetails
	{
		public double TotalPounds { get; set; }
		public decimal TotalValue { get; set; }
		public int TotalDonations { get; set; }
	}

	public class OverallImpactDetails
	{
		public int TotalOverallImpactToday { get; set; }
		public int TotalOverallDeployedImpact { get; set; }
	}
}