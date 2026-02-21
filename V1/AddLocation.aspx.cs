using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;

public partial class V1_AddLocation : BaseOrganizationWebForm
{
	public string _userId;
	public string ticketId;

	protected void Page_Load(object sender, EventArgs e)
	{
		_userId = Request.QueryString["userId"];
		ticketId = Request.QueryString["ticketId"];

		if (!IsPostBack)
		{
			ListItemCollection statesList = new ListItemCollection();
			foreach (string state in States.Names())
			{
				ListItem li = new ListItem(state, state);
				statesList.Add(li);
			}

			ddlState.DataSource = statesList;
			ddlState.DataBind();
		}
	}

	protected void btnSubmit_Click(object sender, EventArgs e)
	{
		//Check the id, if the location already exists, send to the location edit page.
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

		if (!String.IsNullOrEmpty(hidAddressData.Value))
		{
			string hiddenAddressData = hidAddressData.Value;
			string[] addressArray = hiddenAddressData.Split(Convert.ToChar("|"));

			var profile = (from p in dc.Profiles
						   where p.UserId == new Guid(_userId)
						   select p).SingleOrDefault();

			profile.City = txtCity.Value;
			profile.State = ddlState.SelectedValue;
			dc.SubmitChanges();

			Response.Redirect("/V1/ViewTicket.aspx?TicketId=" + ticketId);
		}
		else
		{
			//Error sending data.
		}
	}
}