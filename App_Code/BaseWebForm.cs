using System;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

/// <summary>
/// Summary description for BaseWebForm
/// </summary>
public class BaseWebForm : System.Web.UI.Page, IRequiresSessionState
{
    private Guid m_userId;
    private Guid m_userOrganizationId;
    public BaseWebForm()
	{
		if (User.Identity.IsAuthenticated)
		{
			if(Membership.GetUser() != null)
			{
				var user = Membership.GetUser();
				if (user != null && user.ProviderUserKey != null)
				{
					m_userId = new Guid(user.ProviderUserKey.ToString());
				}
				else
				{
					throw new Exception("User is authenticated but could not retrieve membership details.");
				}

				//Get this users organization id.
				CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
				var userOrganization = (from uo in dc.UserOrganizations
										join o in dc.Organizations on uo.OrganizationId equals o.OrganizationId
										where uo.UserId == m_userId && o.IsActive == true && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
										select new { o.Name, o.OrganizationId }).Take(1).SingleOrDefault();

				if (userOrganization != null)
				{
					m_userOrganizationId = userOrganization.OrganizationId;
				}
			}
			else
			{
				SignOutUser();
			}
        }
	}

public void SignOutUser()
{
    try
    {
        HttpContext ctx = HttpContext.Current;
        if (ctx == null)
        {
            // Nothing to do if no HttpContext
            return;
        }

        // Abandon session if available
        try
        {
            if (ctx.Session != null)
            {
                ctx.Session.Abandon();
            }
        }
        catch (Exception exSession)
        {
            System.Diagnostics.Trace.TraceWarning("SignOutUser: Session.Abandon failed: " + exSession.Message);
        }

        // Sign out forms auth (safe)
        try
        {
            FormsAuthentication.SignOut();
        }
        catch (Exception exAuth)
        {
            System.Diagnostics.Trace.TraceWarning("SignOutUser: FormsAuthentication.SignOut failed: " + exAuth.Message);
        }

        // Clear principal and current user
        try
        {
            try { ctx.User = null; } catch { /* ignore */ }
            try { System.Threading.Thread.CurrentPrincipal = null; } catch { /* ignore */ }
        }
        catch (Exception exPrincipal)
        {
            System.Diagnostics.Trace.TraceWarning("SignOutUser: clearing principal failed: " + exPrincipal.Message);
        }

        // Expire likely cookies defensively
        try
        {
            if (ctx.Response != null)
            {
                // Base list of cookie names to expire
                string[] cookieNamesToExpire = new string[] { FormsAuthentication.FormsCookieName, "ASP.NET_SessionId" };

                // Inspect request cookies defensively and add suspicious names
                try
                {
                    if (ctx.Request != null && ctx.Request.Cookies != null)
                    {
                        string[] keys = ctx.Request.Cookies.AllKeys;
                        foreach (string key in keys)
                        {
                            if (String.IsNullOrEmpty(key)) continue;
                            string lower = key.ToLowerInvariant();
                            if (lower.Contains("auth") || lower.Contains("session"))
                            {
                                bool found = false;
                                for (int i = 0; i < cookieNamesToExpire.Length; i++)
                                {
                                    if (cookieNamesToExpire[i] == key) { found = true; break; }
                                }
                                if (!found)
                                {
                                    Array.Resize(ref cookieNamesToExpire, cookieNamesToExpire.Length + 1);
                                    cookieNamesToExpire[cookieNamesToExpire.Length - 1] = key;
                                }
                            }
                        }
                    }
                }
                catch (Exception exReqCookies)
                {
                    System.Diagnostics.Trace.TraceWarning("SignOutUser: reading request cookies failed: " + exReqCookies.Message);
                }

                // Expire each cookie by setting with past date
                foreach (var name in cookieNamesToExpire)
                {
                    try
                    {
                        var expired = new HttpCookie(name ?? string.Empty, string.Empty)
                        {
                            Expires = DateTime.UtcNow.AddYears(-1),
                            HttpOnly = true,
                            Path = "/"
                        };
                        try
                        {
                            ctx.Response.Cookies.Set(expired);
                        }
                        catch
                        {
                            // Some hosts/platforms may not support Set; fall back to Add
                            try { ctx.Response.Cookies.Add(expired); } catch { /* swallow */ }
                        }
                    }
                    catch (Exception exCookie)
                    {
                        System.Diagnostics.Trace.TraceWarning("SignOutUser: expiring cookie failed (" + name + "): " + exCookie.Message);
                    }
                }
            }
        }
        catch (Exception exCookieOuter)
        {
            System.Diagnostics.Trace.TraceWarning("SignOutUser: cookie clearing failed: " + exCookieOuter.Message);
        }

        // Redirect to login if safe (no ThreadAbortException)
        try
        {
            if (ctx.Response != null)
            {
                bool isBeingRedirected = false;
                try
                {
                    // HttpResponse.IsRequestBeingRedirected is a property in .NET Framework
                    isBeingRedirected = ctx.Response.IsRequestBeingRedirected;
                }
                catch
                {
                    // If property isn't available for some host, assume not redirected
                    isBeingRedirected = false;
                }

                if (!isBeingRedirected)
                {
                    ctx.Response.Redirect("~/V1/SignIn.aspx", false);
                    try
                    {
                        if (ctx.ApplicationInstance != null)
                        {
                            ctx.ApplicationInstance.CompleteRequest();
                        }
                    }
                    catch { /* swallow */ }
                }
            }
        }
        catch (Exception exRedirect)
        {
            System.Diagnostics.Trace.TraceWarning("SignOutUser: Redirect failed: " + exRedirect.Message);
        }
    }
    catch (Exception ex)
    {
        // Never let sign out throw up the stack
        System.Diagnostics.Trace.TraceError("SignOutUser: Unexpected error: " + ex.Message);
    }
}


	/// <summary>
	/// Retrieves the user's first and last name from the Profile table.
	/// </summary>
	/// <param name="userId">The user's GUID.</param>
	/// <returns>The full name of the user, or "User not found" if the user does not exist.</returns>
	public static string GetUserFullName(Guid userId)
	{
		using (var dc = new CrowdReliefDBDataContext())
		{
			// Query the Profile table to get the user's first and last name
			var user = (from p in dc.Profiles
						where p.UserId == userId
						select new
						{
							FirstName = p.Firstname,
							LastName = p.Lastname
						}).FirstOrDefault();

			// Return the full name if the user exists, otherwise return "User not found"
			return user != null
				? string.Format("{0} {1}", user.FirstName, user.LastName)
				: "User not found";
		}
	}
	public Organization GetUsersPrimaryOrganization(Guid userId)
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		var bestMatch = (from uo in dc.UserOrganizations
						 join o in dc.Organizations on uo.OrganizationId equals o.OrganizationId
						 where uo.UserId == userId
						 let priority = uo.IsPrimary ? 1 : uo.IsOwner ? 2 : 3
						 orderby priority, uo.CreatedOn descending
						 select o)
						.FirstOrDefault();

		return bestMatch;
	}

	public static bool IsUserTeamAdministrator(string organizationId, string userId)
	{
		bool isUserTeamAdministrator = false;
		if (HttpContext.Current.User.Identity.IsAuthenticated == true)
		{
			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
			isUserTeamAdministrator = dc.UserOrganizations.Any(uo => uo.OrganizationId == new Guid(organizationId) 
			&& uo.UserId == new Guid(userId) 
			&& uo.IsTeamAdministrator == true
			&& (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending));
		}
		return isUserTeamAdministrator;
	}

	public static bool IsUserIdOwner(string organizationId, string userId)
	{
		bool isOwner = false;
		if (HttpContext.Current.User.Identity.IsAuthenticated == true)
		{
			CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
			var userOrganizationOwner = (from uo in dc.UserOrganizations
										 join o in dc.Organizations on uo.OrganizationId equals o.OrganizationId
										 where o.OwnerId == new Guid(userId)
										 && uo.OrganizationId == new Guid(organizationId)
										 && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
										 select o).Take(1).SingleOrDefault();

			if (userOrganizationOwner != null)
			{
				isOwner = true;
			}
		}
		return isOwner;
	}

	public static string FormatPhoneNumberAsLink(string phoneNumber)
    {
        if (string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length != 10 || !phoneNumber.All(char.IsDigit))
        {
            return string.Empty; // Return an empty string if the input is null, empty, or not a valid 10-digit number
        }

        string formattedNumber = String.Format("{0:(###) ###-####}", Convert.ToInt64(phoneNumber));
        return "<a href=\"tel:" + phoneNumber + "\">" + formattedNumber + "</a>";
    }

    public string GetsDisastersForDropDown()
    {
        string preselectedDisasterJQuery = string.Empty;
        string returnedEventName = string.Empty;
        return GetsDisastersForDropDown(string.Empty, out preselectedDisasterJQuery, out returnedEventName);
    }
    public string GetsDisastersForDropDown(string eventId)
    {
        string preselectedDisasterJQuery = string.Empty;
        string returnedEventName = string.Empty;
        return GetsDisastersForDropDown(eventId, out preselectedDisasterJQuery, out returnedEventName);
    }
    public string GetsDisastersForDropDown(string eventId, out string preselectedDisasterJQuery, out string returnedEventName)
    {
        string disasterDropDown = string.Empty;
        returnedEventName = string.Empty;
        preselectedDisasterJQuery = string.Empty;

        CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
        var disasters = from d in dc.Events
                        orderby d.BeginDate descending
                        select new { d };

        int idNumber = 0;
        foreach (var disaster in disasters)
        {
            string disasterDate = String.Format("{0:Y}", disaster.d.BeginDate);
            disasterDropDown = disasterDropDown + "<option value=\"" + disaster.d.URLFriendlyName + "\">" + disasterDate + " - " + disaster.d.Name + "</option>" + Environment.NewLine;
            idNumber = idNumber + 1;
        }
        if (!String.IsNullOrEmpty(eventId))
        {
            //Hide the Dropdown and show the selected disaster
            var disaster = (from d in dc.Events
                            where d.EventId == new Guid(eventId)
                            orderby d.BeginDate descending
                            select new { d }).SingleOrDefault();

            string disasterDate = String.Format("{0:Y}", disaster.d.BeginDate);
            preselectedDisasterJQuery = "$(\"#btn-dropdown.disasterEvent\").html('" + disaster.d.Name + " - " + disasterDate + "');";

            var eventDetails = (from ev in dc.Events
                                where ev.EventId == new Guid(eventId)
                                select ev).SingleOrDefault();

            if (eventDetails != null)
            {
                returnedEventName = eventDetails.Name;
            }
        }

        return disasterDropDown;
    }
    public static bool AddNotifications(NotificationType notificationType, FeatureTypeEnum featureType, string title, string description,
                                     Guid recipientUserId, bool postToStream, string redirectURLParameters,Guid orgId)
    {
        try
        {
            using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
            {
                var featureTypeId = dc.FeatureTypes.Where(x => x.FeatureName == featureType.ToString()).Select(x => x.FeatureTypeId).FirstOrDefault();
                if (featureTypeId != null)
                {
                    Notification notification = new Notification
                    {
                        NotificationId = Guid.NewGuid(),
                        NotificationType = (int)notificationType,
                        Title = title,
                        Description = description,
                        FeatureTypeId = featureTypeId,
                        SenderUserId = new Guid(Membership.GetUser().ProviderUserKey.ToString()),
                        RecipientUserId = recipientUserId,
                        PostToStream = postToStream,
                        CreatedOn = DateTime.Now,
                        RedirectURLParameters = redirectURLParameters,
                        OrganizationId = orgId  
                    };
                    dc.Notifications.InsertOnSubmit(notification);
                    dc.SubmitChanges();
                    return true;
                }
                return false;
            }
        }

        catch (Exception ex)
        {
            Console.WriteLine("Error occurred: " + ex.Message);
            return false;
        }
    }

    public Guid userOrganizationId
    {
        get
        { return m_userOrganizationId; }
        set
        { m_userOrganizationId = value; }
    }
    public Guid userId
    {
        get
        { return m_userId; }
        set
        { m_userId = value; }
    }
}