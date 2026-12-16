using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_UserControls_AdminNavigation : System.Web.UI.UserControl
{
	public string UserId { get; set; }
	public string OrganizationId { get; set; }
	public string URLFriendlyName { get; set; }
	protected void Page_Load(object sender, EventArgs e)
	{
		if(HttpContext.Current.User.Identity.IsAuthenticated && !string.IsNullOrEmpty(UserId) && !string.IsNullOrEmpty(OrganizationId) && !string.IsNullOrEmpty(URLFriendlyName))
		{
			 TeamRoles teamRoles = TeamRoleService.GetTeamRoles(
				new Guid(UserId), 
				new Guid(OrganizationId), 
				HttpContext.Current.User.IsInRole("Administrator"));
		
			if ((teamRoles.IsTeamOwner || teamRoles.IsTeamAdministrator) || teamRoles.IsSiteAdministrator)
			{
				hypTeamSettings.NavigateUrl = "/V1/NonProfitAdministration/TeamManagement.aspx?organizationId=" + OrganizationId;
				hypTeamTimeSummary.NavigateUrl = "/V1/NonProfitAdministration/TimeSheets.aspx?userActionModal=false&organizationId=" + OrganizationId;
				hypViewDeployments.NavigateUrl = "/V1/NonProfit/Deployments.aspx?organizationId=" + OrganizationId;
				hypAddDeployment.NavigateUrl = "/V1/NonProfitAdministration/RespondToEvent.aspx?organizationId=" + OrganizationId;
				hypOverallImpact.NavigateUrl = "/Team/" + URLFriendlyName;
				hypTodaysImpact.NavigateUrl = "/SituationReport/" + URLFriendlyName + "/" + DateTime.Now.ToString("yyyy-MM-dd");
			}
		}
	}
}