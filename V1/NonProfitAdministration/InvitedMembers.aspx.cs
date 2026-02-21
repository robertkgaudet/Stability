using CrowdRelief;
using GoogleMapsAPI.Places;
//using Org.BouncyCastle.Crypto;
//using Org.BouncyCastle.Tls;
using Stripe;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IdentityModel.Metadata;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
public partial class V1_NonProfit_InvitedMembers : BaseOrganizationWebForm
{
    protected void Page_Load(object sender, EventArgs e)
    {
		string organizationId = Request.QueryString["organizationId"];
        LoadInvitedMemberList(organizationId);
    }

    private void LoadInvitedMemberList(string organizationId)
    {
        using (CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext())
        {
            var invitedMembers = (from uoi in dc.UserOrganizationInvites
                                  where uoi.InvitationCancelled==false
								  && uoi.OrganizationId == new Guid(organizationId)
								  orderby uoi.CreatedOn descending
                                  select new
                                  {
									  uoi.EmailAddress,
									  uoi.CreatedOn,
									  uoi.UserOrganizationInviteId,
									  uoi.InvitationCancelled,
									  uoi.HasAccepted,
                                      Status = uoi.HasAccepted == true ? "Member" : "Not a Member"
                                  });
            rptInvitedMembers.DataSource = invitedMembers;
            rptInvitedMembers.DataBind();
        }
    }

    [WebMethod]
    public static bool CancelInviteById(string userOrgInviteId)
    {
        using (var dc = new CrowdReliefDBDataContext())
        {
            var inviteMember = dc.UserOrganizationInvites.FirstOrDefault(f => f.UserOrganizationInviteId == new Guid(userOrgInviteId));

            if (inviteMember != null)
            {
                inviteMember.InvitationCancelled = true;
                dc.SubmitChanges();
            }
        }
        return true;
    }

    [WebMethod]
    public static bool ResendInviteById(string userOrgInviteId)
    {
        using (var dc = new CrowdReliefDBDataContext())
        {
            var inviteMember = dc.UserOrganizationInvites.FirstOrDefault(f => f.UserOrganizationInviteId == new Guid(userOrgInviteId));

            if (inviteMember != null)
            {
                var organizationInfo = (from p in dc.Profiles
                                        join o in dc.UserOrganizations on p.UserId equals o.UserId
                                        where o.OrganizationId == inviteMember.OrganizationId
                                        select new { organizationName = o.Organization.Name, o.Organization.URLFriendlyName, p.Firstname, senderName = p.Firstname + " " + p.Lastname }).FirstOrDefault();
				
				Guid userId = Guid.Empty;
				MembershipUser user = Membership.GetUser();
				if (user != null)
				{
					userId = (Guid)user.ProviderUserKey;
				}

				//Sender information.
				var profile = (from p in dc.Profiles
							   where p.UserId == userId
							   select new { sendersName = p.Firstname + " " + p.Lastname, p.Firstname }).FirstOrDefault();

				string senderName = string.Empty;
				string firstName = string.Empty;
				if (profile != null)
				{
					senderName = profile.sendersName;
					firstName = profile.Firstname;
				}

				string organizationName = organizationInfo.organizationName;
				string urlFriendlyName = organizationInfo.URLFriendlyName;

				ListDictionary ldEmailBodyReplacements = new ListDictionary();
                ldEmailBodyReplacements.Add("<% FirstName %>", firstName);
                ldEmailBodyReplacements.Add("<% OrganizationName %>", organizationName);
				ldEmailBodyReplacements.Add("<% URLFriendlyName %>", urlFriendlyName);
				ldEmailBodyReplacements.Add("<% SenderName %>", senderName);

				string emailFrom				= ConfigurationManager.AppSettings["emailFrom"].ToString();
                string emailFromDisplayName		= ConfigurationManager.AppSettings["emailFromDisplayName"].ToString();
                string emailError				= string.Empty;

				Tools.SendEmail(
					string.Empty,
					senderName + " Has Invited You To Join " + organizationName + " On Stability.org",
					ldEmailBodyReplacements,
					inviteMember.EmailAddress,
					string.Empty,
					senderName,
					emailFrom,
					"~\\EmailTemplates\\MemberInvitation.html",
					out emailError
					);

                inviteMember.EmailSent = true;
                inviteMember.CreatedOn = DateTime.Now;
                dc.SubmitChanges();
            }
        }
        return true;
    }
}