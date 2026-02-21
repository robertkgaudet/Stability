<%@ WebHandler Language="C#" Class="VideoLinkHandler" %>
using System;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;

public class VideoLinkHandler : IHttpHandler

{public void ProcessRequest(HttpContext context)
	{
		string method = context.Request.HttpMethod;
		string organizationId = context.Request["organizationId"];
		using (var db = new CrowdReliefDBDataContext()) // Replace with your DataContext name.
		{
			if (method == "POST" && context.Request["method"] == "DELETE")
			{
				HandleDeleteRequest(context, db);
			}
			else if (method == "GET")
			{
				HandleGetRequest(context, db, organizationId);
			}
			else if (method == "POST")
			{
				HandlePostRequest(context, db, organizationId);
			}
			else
			{
				context.Response.StatusCode = 405; // Method Not Allowed
				context.Response.Write("Method not allowed.");
			}
		}
	}

	private void HandleGetRequest(HttpContext context, CrowdReliefDBDataContext db, string organizationId)
	{
		var links = db.VideoLinks
			.Where(vl => vl.OrganizationId == new Guid(organizationId) && vl.VideoTypeId == 2)// 2 is website video, 1 is program video
			.Select(vl => new
			{
				vl.VideoLinkId,
				vl.URL,
				Title = vl.Title,
				Description = vl.Description
			}).ToList();

		var serializer = new JavaScriptSerializer();
		string json = serializer.Serialize(links);

		context.Response.ContentType = "application/json";
		context.Response.Write(json);
	}

	private void HandlePostRequest(HttpContext context, CrowdReliefDBDataContext db, string organizationId)
	{
		string url = context.Request["url"];
		string title = context.Request["title"];
		string description = context.Request["description"]; // Get the description
		if (string.IsNullOrEmpty(title))
		{
			title = "Untitled"; // Default title if none is provided
		}
		if (string.IsNullOrEmpty(url))
		{
			context.Response.StatusCode = 400; // Bad Request
			context.Response.Write("URL cannot be empty.");
			return;
		}

		var videoLink = new VideoLink { Title = title, Description = description, VideoTypeId = 2, OrganizationId = new Guid(organizationId), URL = url, CreatedOn = DateTime.Now, VideoLinkId = Guid.NewGuid(), ViewCount = 0, IsActive = true };
		db.VideoLinks.InsertOnSubmit(videoLink);
		db.SubmitChanges();

		var serializer = new JavaScriptSerializer();
		string json = serializer.Serialize(new
		{
			VideoLinkId = videoLink.VideoLinkId,
			URL = videoLink.URL,
			Title = videoLink.Title,
			Description = videoLink.Description
		});

		context.Response.ContentType = "application/json";
		context.Response.Write(json);
	}

	private void HandleDeleteRequest(HttpContext context, CrowdReliefDBDataContext db)
	{
		string videoLinkId = context.Request["videoLinkId"];

		var videoLink = db.VideoLinks.SingleOrDefault(vl => vl.VideoLinkId == new Guid(videoLinkId));

		if (videoLink != null)
		{
			db.VideoLinks.DeleteOnSubmit(videoLink);
			db.SubmitChanges();
		}

		context.Response.StatusCode = 200; // Success
	}

	public bool IsReusable
	{
		get { return false; }
	}
}