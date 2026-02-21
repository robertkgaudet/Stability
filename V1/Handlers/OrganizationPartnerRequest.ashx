<%@ WebHandler Language="C#" Class="OrganizationPartnerRequest" %>

using System;
using System.Web;
using System.Linq;

public class OrganizationPartnerRequest : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";

        try
        {
            string action = context.Request["action"];
            string requestingOrganizationId = context.Request["RequestingOrganizationId"];
            string acceptingOrganizationId = context.Request["AcceptingOrganizationId"];

            if (string.IsNullOrEmpty(requestingOrganizationId) || string.IsNullOrEmpty(acceptingOrganizationId))
            {
                context.Response.StatusCode = 400;
                context.Response.Write("{\"success\": false, \"message\": \"Invalid parameters.\"}");
                return;
            }

            using (var db = new CrowdReliefDBDataContext())
            {
                Guid requestingOrgId = Guid.Parse(requestingOrganizationId);
                Guid acceptingOrgId = Guid.Parse(acceptingOrganizationId);

                if (action == "remove")
                {
                    // Remove all instances of the partnership
                    var partnerships = db.OrganizationOrganizations
                        .Where(o => (o.RequestingOrganizationId == requestingOrgId && o.AcceptingOrganizationId == acceptingOrgId) ||
                                    (o.RequestingOrganizationId == acceptingOrgId && o.AcceptingOrganizationId == requestingOrgId))
                        .ToList();

                    if (partnerships.Any())
                    {
                        db.OrganizationOrganizations.DeleteAllOnSubmit(partnerships);
                        db.SubmitChanges();
                        context.Response.Write("{\"success\": true, \"message\": \"All instances of the partnership have been removed successfully.\"}");
                    }
                    else
                    {
                        context.Response.StatusCode = 404;
                        context.Response.Write("{\"success\": false, \"message\": \"No partnership found to remove.\"}");
                    }
                }
                else
                {
                    // Check if a partnership already exists
                    var existingPartnership = db.OrganizationOrganizations
                        .FirstOrDefault(o => (o.RequestingOrganizationId == requestingOrgId && o.AcceptingOrganizationId == acceptingOrgId) ||
                                             (o.RequestingOrganizationId == acceptingOrgId && o.AcceptingOrganizationId == requestingOrgId));

                    if (existingPartnership != null)
                    {
                        context.Response.StatusCode = 409; // Conflict
                        context.Response.Write("{\"success\": false, \"message\": \"A partnership request already exists between these organizations.\"}");
                        return;
                    }

                    // Insert a new partnership request
                    string organizationOrganizationStatusId = "1d330c37-ca5c-48a0-b04d-9fc4d4333c44"; // Pending status
                    Guid organizationOrganizationId = Guid.NewGuid();

                    var newPartnership = new OrganizationOrganization
                    {
                        OrganizationOrganizationId = organizationOrganizationId,
                        RequestingOrganizationId = requestingOrgId,
                        AcceptingOrganizationId = acceptingOrgId,
                        OrganizationOrganizationStatusId = Guid.Parse(organizationOrganizationStatusId),
                        RequestedOn = DateTime.UtcNow,
                        IsActive = true
                    };

                    db.OrganizationOrganizations.InsertOnSubmit(newPartnership);
                    db.SubmitChanges();

                    context.Response.Write("{\"success\": true, \"message\": \"Partnership request submitted successfully.\"}");
                }
            }
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.Write("{\"success\": false, \"message\": \"" + ex.Message + "\"}");
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }
}