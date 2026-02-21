<%@ WebHandler Language="C#" Class="PositionAutoComplete" %>

using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.SessionState;
using System.Collections.Generic;
using Newtonsoft.Json;
using System;


[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class PositionAutoComplete : IHttpHandler, IReadOnlySessionState
{

	CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

    public void ProcessRequest(HttpContext context)
    {
       context.Response.ContentType = "application/json";

        string method = context.Request["method"];
        string userId = context.Request["userId"];
        string organizationId = context.Request["organizationId"];

        if (method == "GetSuggestions")
        {
            GetSuggestions(context, userId, organizationId);
        }
        else if (method == "SaveNewValues")
        {
            SaveNewValues(context, userId, organizationId);
        }
    }

    private void GetSuggestions(HttpContext context, string userId, string organizationId)
    {
        string term = context.Request["term"];
        var suggestions = dc.Positions
            .Where(p => p.Name.Contains(term) && p.OrganizationId == new Guid(organizationId))
            .OrderBy(p => p.Name)
            .Select(p => p.Name)
            .ToList();

        string json = JsonConvert.SerializeObject(suggestions);
        context.Response.ContentType = "application/json";
		context.Response.Write(json);
    }
			
	private void SaveNewValues(HttpContext context, string userId, string organizationId)
    {
        string newValuesJson = context.Request["newValues"];
		//string userId = context.Request["userId"];
        List<string> newValues = new JavaScriptSerializer().Deserialize<List<string>>(newValuesJson);

        foreach (var newValue in newValues)
        {
            var existingPosition = dc.Positions.FirstOrDefault(p => p.Name == newValue);

            if (existingPosition == null)
            {
                Position newPosition = new Position
                {
                    Name = newValue,
					OrganizationId = new Guid(organizationId),
					CreatedBy = new System.Guid(userId)
                };
                dc.Positions.InsertOnSubmit(newPosition);
            }
        }

        dc.SubmitChanges();
        context.Response.Write("{\"status\": \"success\"}");
    }

	public bool IsReusable
	{
		get { return false; }
	}
}