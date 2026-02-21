using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.IdentityModel.Metadata;
using CrowdRelief;
using System.Collections.Specialized;

public partial class V1_Login : BaseWebForm
{
	string returnUrl = string.Empty;
	protected void Page_Load(object sender, EventArgs e)
    {
		returnUrl = Request.QueryString["ReturnUrl"];
		if (!String.IsNullOrEmpty(returnUrl))
		{
			returnUrl = HttpUtility.UrlDecode(returnUrl);
		}

		if (User.Identity.IsAuthenticated)
        {
            Response.Redirect("/V1/LandingPage.aspx", false);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text;
        string password = txtPassword.Text;

        int result = 0;

        bool isUserNumber = Int32.TryParse(username, out result);

        if (isUserNumber)
        {
            //Get the username for this user
            CrowdReliefDBDataContext dc1 = new CrowdReliefDBDataContext();

            var userInfo = (from p in dc1.Profiles
                            join u in dc1.aspnet_Users on p.UserId equals u.UserId
                            where p.ProfileNumber == result
                            select new { u.UserName }).SingleOrDefault();

            if (userInfo != null)
            {
                username = userInfo.UserName;
            }
        }
		var user = Membership.GetUser(username);
		if (user == null)
		{
			lblErrorMessage.Text = "Username does not exist.";
			lblErrorMessage.Visible = true;
		}
		else if (!Membership.ValidateUser(username, password))
		{
			lblErrorMessage.Text = "Incorrect password.";
			lblErrorMessage.Visible = true;
		}
		else
		{
			// Success: proceed with login

			// Validate the user against the Membership framework user store
			if (Membership.ValidateUser(username, password))
			{
				FormsAuthentication.SetAuthCookie(username, true);

				CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
				var userId = (from u in dc.aspnet_Users
							  where u.UserName == username
							  select u.UserId).SingleOrDefault();
				ListDictionary ldEmailBodyReplacements = new ListDictionary();
				ldEmailBodyReplacements.Add("<% UserName %>", username);
				ldEmailBodyReplacements.Add("<% UserId %>", userId.ToString());
				string error = string.Empty;
				Tools.SendEmail(
				string.Empty,
				"Stability User Has Signed In",
				ldEmailBodyReplacements,
				"robgaudet@stability.org",
				"Stability Login Alert, " + username + " Signed In",
				string.Empty,
				string.Empty,
				"~\\EmailTemplates\\SignIn.html",
				out error);

				Redirect(username);
			}
			else
			{
				//Error
				lblErrorMessage.Text = "Unknown error, check your username or password and try again.";
				lblErrorMessage.Visible = true;
			}
		}
	}

    protected void Redirect(string username)
    {
        //SEND USER TO THEIR MOST RECENT CAUSE PAGE.

        string urlRedirect = string.Empty;
        if (returnUrl != null)
        {
            urlRedirect = returnUrl;
        }
        else
        {
            MembershipUser user = Membership.GetUser(txtUsername.Text);

            if (user != null)
            {
                urlRedirect = "/V1/LandingPage.aspx";

				//Does the user belong to a team yet?
				//If not, send to the team page.

				//Does user have a ticket? Send them there.
				CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
				var help = (from h in dc.Helps
							where h.UserId == new Guid(user.ProviderUserKey.ToString())
							orderby h.CreatedOn descending
							select new { h.HelpNumber }).Take(1).FirstOrDefault();

				if(help != null)
				{
					//////TODO
					//////TODO
					//Should send the user to a page to view their ticket or their team.

					//urlRedirect = "/V1/ViewTicket.aspx?ticketid=" + help.HelpNumber;
				}
				else
				{
					Organization usersPrimaryOrganization = GetUsersPrimaryOrganization(new Guid(user.ProviderUserKey.ToString()));

					if (usersPrimaryOrganization == null)
					{
						urlRedirect = "/V1/NonProfit/TeamList.aspx?team=false";
					}
					else
					{
						//Does the team have a deployment the user can join.
						urlRedirect = "/Team/" + usersPrimaryOrganization.URLFriendlyName;
					}
				}
			}
        }

        Response.Redirect(urlRedirect);
    }
}