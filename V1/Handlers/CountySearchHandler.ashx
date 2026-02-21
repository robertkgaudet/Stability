<%@ WebHandler Language="C#" Class="CountySearchHandler" %>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;

public class CountySearchHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string query = context.Request["q"] != null ? context.Request["q"] : "";
		string organizationId = context.Request["organizationId"] != null ? context.Request["organizationId"] : ""; // Get stateCode from query string
        string stateCodeFilter = context.Request["stateCode"] != null ? context.Request["stateCode"] : ""; // Get stateCode from query string

        context.Response.ContentType = "application/json";

        using (CrowdReliefDBDataContext db = new CrowdReliefDBDataContext())
        {
			//Get by org id or parent 
            var counties = (from c in db.Counties
                                join s in db.USStates on c.Code equals s.Code
								join ol in db.OrganizationLocations on c.CountyId equals ol.CountyId
								join o in db.Organizations on ol.OrganizationId equals o.OrganizationId
                                //where stateCodeFilter == "" || s.Code.ToLower() == stateCodeFilter.ToLower() // Apply state filter if provided
								where o.ParentOrganizationId == new Guid(organizationId)
								|| o.OrganizationId == new Guid(organizationId)
                                select new
                                {
                                    County = c.Name,
                                    State = s.Name,
                                    StateCode = s.Code,
									OrganizationId = o.OrganizationId,
									OrganizationName = o.Name
                                }).Distinct().ToList(); // pull into memory

            // Normalize query
            string cleaned = new string(query.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)).ToArray());
            string normalized = ReplaceIgnoreCase(cleaned, "Saint", "St").Trim().ToLower();
            string[] words = normalized.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

           var results = counties
                .Select(x =>
                {
                    string countyName = ReplaceIgnoreCase(x.County, "Saint", "St").ToLower();
                    string stateName = x.State.ToLower();
                    string stateCode = x.StateCode.ToLower();
					string returnedOrganizationId = x.OrganizationId.ToString();
					string returnedOrganizationName = x.OrganizationName;

                    bool allWordsMatch = true;
                    foreach (string w in words)
                    {
                        if (!countyName.Contains(w) && !stateName.Contains(w) && !stateCode.Contains(w))
                        {
                            allWordsMatch = false;
                            break;
                        }
                    }

                    int score = 0;

                    // Add relevance score
                    if (countyName == normalized) score += 100;
                    if (stateName == normalized || stateCode == normalized) score += 100;

                    if (words.Length == 2)
                    {
                        if (countyName == words[0] && (stateName == words[1] || stateCode == words[1]))
                            score += 200; // perfect match: "orange county" "fl"
                        else if (countyName == words[1] && (stateName == words[0] || stateCode == words[0]))
                            score += 200; // "fl orange county"
                    }

                    return new
                    {
                        id = x.County + ", " + x.StateCode,
                        text = x.County + " County, " + x.State,
                        county = x.County,
                        state = x.State,
                        score = allWordsMatch ? score : -1,
						returnedOrganizationId = returnedOrganizationId,
						returnedOrganizationName = returnedOrganizationName
                    };
                })
                .Where(x => x.score >= 0)
                .OrderByDescending(x => x.score)
                .ThenBy(x => x.county)
                .Take(10)
                .ToList();

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            context.Response.Write(serializer.Serialize(results));
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }

    // ✅ This must be outside ProcessRequest, inside the class
    public static string ReplaceIgnoreCase(string input, string search, string replacement)
    {
        return Regex.Replace(
            input,
            Regex.Escape(search),
            replacement.Replace("$", "$$"),
            RegexOptions.IgnoreCase);
    }
}