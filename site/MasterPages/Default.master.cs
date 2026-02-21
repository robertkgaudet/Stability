using Stripe.Terminal;
using System;
using System.Activities;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class site_MasterPages_Default : System.Web.UI.MasterPage
{   //PAGE META TAGS
	public string _pageTitle = string.Empty;
	public string _pageDescription = string.Empty;

	//FB META TAGS
	public string _fbImage = string.Empty;
	public string _fbDescription = string.Empty;
	public string _fbURL = string.Empty;
	public string _fbImageType = string.Empty;
	public string _fbSite_name = string.Empty;

	public string organizationId = string.Empty;
	public string organizationName = string.Empty;
	public string urlFriendlyName = string.Empty;
	public string logo = string.Empty;
	public string donateURL = string.Empty;
	public string volunteerURL = string.Empty; 
	public string _linkVolunteerOpportunitiesOpportunities = string.Empty;
	public bool isWebsiteActive = false;
	public bool _showGallery = true;
	public bool _showVideo = true;
	public bool _showPartners = true;
	public bool _showAbout = true;
	string causePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["causePhotoFolder"].ToString();
	protected void Page_Load(object sender, EventArgs e)
	{
		organizationId = Request.QueryString["organizationId"];
		urlFriendlyName = Request.QueryString["urlFriendlyName"];
		imgLogo.Visible = false;
		litLogo.Visible = false;
		_fbImage = "https://www.stability.org" + causePhotoFolder + "businesscoverimage.png";

		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();

		if (String.IsNullOrEmpty(organizationId) && String.IsNullOrEmpty(urlFriendlyName))
		{
			Response.Write("No Organization Id Was Provided. Contact site administrators at Support@Stability.org.");
			Response.End();
		}

		Organization organization;
		if (!String.IsNullOrEmpty(urlFriendlyName))
		{
			organization = (from o in dc.Organizations
							where o.URLFriendlyName == urlFriendlyName
							select o).SingleOrDefault();
		}
		else
		{
			organization = (from o in dc.Organizations
							where o.OrganizationId == new Guid(organizationId)
							select o).SingleOrDefault();

			urlFriendlyName = organization.URLFriendlyName;
		}

		if (organization != null)
		{
			organizationName = organization.Name;

			string proxyWebsiteURL = organization.ProxyWebsiteURL;
			hypTeamPortalLink.HRef = "https://www.stability.org/team/" + urlFriendlyName;

			if (!String.IsNullOrEmpty(proxyWebsiteURL))
			{
				hypStability.NavigateUrl = proxyWebsiteURL;
				hypLogoLink.HRef = proxyWebsiteURL;
			}
			else
			{
				hypLogoLink.HRef = "https://www.stability.org/w/" + urlFriendlyName;
				hypStability.NavigateUrl = "https://www.stability.org/team/" + urlFriendlyName;
			}

			if (organization.CoverImage != null)
			{
				//Set the fb image.
				_fbImage = causePhotoFolder + organization.CoverImage;
				_fbImageType = GetImageContentType(organization.CoverImage);
			}

			if (organization.IsWebsiteActive != null && organization.IsWebsiteActive == true)
			{
				divMainContent.Visible = true;
			}
			else
			{
				divAdContent.Visible = true;
			}

			//Page logo or text only if no logo is sent.
			if (String.IsNullOrEmpty(organization.Logo))
			{
				litLogo.Visible = true;
				litLogo.Text = organization.Name;
			}
			else
			{
				imgLogo.ImageUrl = "https://www.stability.org/site/Images/Logos/" + organization.Logo;
				imgLogo.AlternateText = organization.Name + " Logo";
				imgLogo.Visible = true;
			}

			liDonate.Visible = false;
			//Set the donate button URL
			if (!String.IsNullOrEmpty(organization.DonationURL))
			{
				liDonate.Visible = true;
				donateURL = organization.DonationURL;
				hypDonate.NavigateUrl = donateURL;
			}

			pContactInfo.Visible = false;
			if (!String.IsNullOrEmpty(organization.City))
			{
				pContactInfo.Visible = true;
				if (!String.IsNullOrEmpty(organization.Address))
				{
					hlAddress.Text = String.Format("{0} <br>{1}, {2} {3}", organization.Address, organization.City, organization.State, organization.Zip);
					hlAddress.NavigateUrl = "https://www.google.com/maps/search/" + HttpUtility.UrlEncode(organization.Address + ", " + organization.City + ", " + organization.State + " " + organization.Zip);
					hlAddress.Target = "_blank"; // Open in a new tab
				}
				else
				{
					hlAddress.Text = String.Format("{0}, {1} {2}", organization.City, organization.State, organization.Zip);
					hlAddress.NavigateUrl = "https://www.google.com/maps/search/" + HttpUtility.UrlEncode(organization.City + ", " + organization.State + " " + organization.Zip);
					hlAddress.Target = "_blank"; // Open in a new tab
				}
			}

			if (!String.IsNullOrEmpty(organization.PublicPhoneNumber))
			{
				hlPhone.Text = FormatPhoneNumber(organization.PublicPhoneNumber);
				hlPhone.NavigateUrl = "tel:" + organization.PublicPhoneNumber;
			}
			else if (!String.IsNullOrEmpty(organization.PrimaryPhone))
			{
				hlPhone.Text = FormatPhoneNumber(organization.PrimaryPhone);
				hlPhone.NavigateUrl = "tel:" + organization.PrimaryPhone;
			}

			if (!String.IsNullOrEmpty(organization.PublicEmail))
			{
				hlEmail.Text = organization.PublicEmail;
				hlEmail.NavigateUrl = "mailto:" + organization.PublicEmail;
			}

			//Load page meta/seo tags.
			LoadMetaTags();

			liAbout.Visible = _showAbout;
			liGallery.Visible = _showGallery;
			liVideo.Visible = _showVideo;
			liPartners.Visible = _showPartners;

			if (!String.IsNullOrEmpty(proxyWebsiteURL))
			{
				hypVolunteerOpportunities.NavigateUrl = proxyWebsiteURL + "#VolunteerOpenings";
			}
			else
			{
				//Show link to volunteer page if there are no open causes.
				if (!String.IsNullOrEmpty(_linkVolunteerOpportunitiesOpportunities))
				{
					//sub page sent a link.
					hypVolunteerOpportunities.NavigateUrl = "https://www.stability.org" + _linkVolunteerOpportunitiesOpportunities;
				}
				else
				{
					if (HttpContext.Current.User.Identity.IsAuthenticated)
					{
						//user is signed in, send to this teams main page.
						hypVolunteerOpportunities.NavigateUrl = "https://www.stability.org/team/" + urlFriendlyName;
					}
					else
					{
					//uSer is not signed in so send to join page.
						hypVolunteerOpportunities.NavigateUrl = "https://www.stability.org/join/" + urlFriendlyName;
					}
				}
			}
		}
	}

	private string FormatPhoneNumber(string phoneNumber)
	{
		if (string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length != 10)
		{
			return phoneNumber; // Return as-is if it's null, empty, or not 10 digits
		}

		return string.Format("({0}) {1}-{2}",
			phoneNumber.Substring(0, 3), // Area code
			phoneNumber.Substring(3, 3), // First 3 digits
			phoneNumber.Substring(6));   // Last 4 digits
	}

	protected void LoadMetaTags()
	{
		title.InnerText = _pageTitle;
		description.Attributes.Add("content", _pageDescription);
		
		fbTitle.Attributes.Add("content", _pageTitle);
		fbImage.Attributes.Add("content", _fbImage);// HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + HttpContext.Current.Request.ApplicationPath + FbImage);
		fbDescription.Attributes.Add("content", _fbDescription);
		fbURL.Attributes.Add("content", HttpContext.Current.Request.Url.AbsoluteUri);
		fbImageType.Attributes.Add("content", _fbImageType); // content="image/jpeg" content="image/png"
		fbSite_name.Attributes.Add("content", _fbSite_name);
	}

	public string GetImageContentType(string filename)
	{
		string fbImageType = string.Empty;
		if (string.IsNullOrEmpty(filename))
		{
			return string.Empty; // Return empty if the filename is null or empty
		}

		// Get the file extension
		string extension = System.IO.Path.GetExtension(filename).ToLower();

		// Determine the content type based on the extension
		switch (extension)
		{
			case ".jpg":
			case ".jpeg":
				return  "image/jpeg";
			case ".png":
				return "image/png";
			default:
				return string.Empty; // Return empty if the extension is not recognized
		}
	}
	public string PageTitle
	{
		get { return _pageTitle; }
		set { _pageTitle = value; }
	}
	public string PageDescription
	{
		get { return _pageDescription; }
		set { _pageDescription = value; }
	}
	public string FbImage
	{
		get { return _fbImage; }
		set { _fbImage = value; }
	}
	public string FbURL
	{
		get { return _fbURL; }
		set { _fbURL = value; }
	}
	public string FbImageType
	{
		get { return _fbImageType; }
		set { _fbImageType = value; }
	}
	public string FbSite_name
	{
		get { return _fbSite_name; }
		set { _fbSite_name = value; }
	}
	public string FbDescription
	{
		get { return _fbDescription; }
		set { _fbDescription = value; }
	}
	public bool ShowVideos
	{
		get { return _showVideo; }
		set { _showVideo = value; }
	}
	public bool ShowAbout
	{
		get { return _showAbout; }
		set { _showAbout = value; }
	}
	public bool ShowPartners
	{
		get { return _showPartners; }
		set { _showPartners = value; }
	}
	public bool ShowGallery
	{
		get { return _showGallery; }
		set { _showGallery = value; }
	}

	public string LinkVolunteerOpportunities
	{
		get { return _linkVolunteerOpportunitiesOpportunities; }
		set { _linkVolunteerOpportunitiesOpportunities = value; }
	}
}
