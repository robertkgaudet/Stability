using System;
using System.IdentityModel.Metadata;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_LandingPage : BaseWebForm
{    
	// Toggle: set this to true if you want ONLY videos
	private bool UseVideosOnly = false;

	private static readonly string[] AllowedImageExts = { ".png", ".jpg", ".jpeg" };
	private static readonly string[] AllowedVideoExts = { ".mp4" };
	public string profilePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["profilePhotoFolder"].ToString();


	protected void Page_Load(object sender, EventArgs e)
	{
		// Dim buttons if anonymous (C# 5.0-friendly checks)
		bool isAuthed = (User != null && User.Identity != null && User.Identity.IsAuthenticated);
		string css = Buttons.Attributes["class"] ?? "buttons";

		if (!IsPostBack && isAuthed)
		{
			// Find controls inside LoginView
			var avatar = loginView.FindControl("UserAvatar") as Image;
			var hypUser = loginView.FindControl("hypUsername") as HyperLink;

			if (avatar != null)
			{
				string photoUrl = GetProfilePhoto(userId.ToString());
				avatar.ImageUrl = ResolveUrl(photoUrl);
			}

			if (hypUser != null)
			{
				hypUser.Text = GetUserFullName(userId.ToString()); // or your friendly display name
				hypUser.NavigateUrl = "/V1/Member/Default.aspx";
			}

			using (var dc = new CrowdReliefDBDataContext()) // replace with your actual LINQ-to-SQL context
			{
				var orgUser = (from o in dc.Organizations
							   join uo in dc.UserOrganizations on o.OrganizationId equals uo.OrganizationId
							   where uo.UserId == userId && uo.IsPrimary == true && (uo.Status == (int)RequestStatus.Approved || uo.Status == (int)RequestStatus.Pending)
							   orderby uo.IsPrimary, o.CreatedOn descending
							   select new { o.Name, o.DonationURL, o.HideTeamList, o.RespondToTickets, o.OrganizationId, o.URLFriendlyName }).Take(1).SingleOrDefault();

				if (orgUser != null)
				{
					hypTeamBoard.NavigateUrl = "/DeploymentBoard/" + orgUser.URLFriendlyName + "/" + DateTime.Today.ToString("yyyy-MM-dd");
					hypTodaysBrief.NavigateUrl = "/SituationReport/" + orgUser.URLFriendlyName + "/" + DateTime.Today.ToString("yyyy-MM-dd");
					hypVolunteerOpenings.NavigateUrl = "/Openings/" + orgUser.URLFriendlyName;
					hypGetHelp.NavigateUrl = "/GetHelp/" + orgUser.URLFriendlyName;
					hypCommunityVolunterability.NavigateUrl = "/V1/Profile/CommunityLandingPage.aspx";
					hypMyTeam.NavigateUrl = "/Team/" + orgUser.URLFriendlyName;
					hypTrackTime.NavigateUrl = "/V1/TrackTime.aspx";

					//Set the teams donation link.
					if (!String.IsNullOrEmpty(orgUser.DonationURL))
					{
						//The team has it's own donation link setup.
						hypDonate.NavigateUrl = orgUser.DonationURL;
					}
					else
					{
						//If user has setup their donation dashboard then show that link.

						var donationCamapaign = (from d in dc.DonationCampaigns
												 where d.OrganizationId == orgUser.OrganizationId
												 select d).FirstOrDefault();

						if (donationCamapaign != null)
						{
							hypDonate.NavigateUrl = "/V1/NonProfit/Donation.aspx?organizationId=" + orgUser.OrganizationId.ToString();
						}
						else
						{
							//If no donation campaign hide the donate button.
							hypDonate.Visible = false;
						}
					}

					bool hideTeamList = orgUser.HideTeamList != null ? (bool)orgUser.HideTeamList : false;
					bool respondToTickets = false;
					hypGetHelp.Visible = false;

					respondToTickets = orgUser.RespondToTickets != null ? (bool)orgUser.RespondToTickets : false;
					if (respondToTickets)
					{
						hypGetHelp.Visible = true;
					}
					else
					{
						hypGetHelp.Visible = true;
						hypGetHelp.NavigateUrl = "/GetHelp";
					}

					if (hideTeamList)
					{
						hypTeamBoard.Visible = false;
					}
				}
				else
				{
					hypGetHelp.Visible = true;
					hypGetHelp.NavigateUrl = "/GetHelp";
					hypMyTeam.Visible = false;
					hypTeamBoard.Visible = false;
					hypTrackTime.Visible = false;
					hypTodaysBrief.Visible = false;
					hypVolunteerOpenings.Visible = false;
					hypMyTeam.Visible = false;
					hypCommunityVolunterability.Visible = false;
				}
			}
		}

		if (isAuthed)
		{
			Buttons.Attributes["class"] = css.Replace(" dimmed", "");
		}
		else
		{
			Buttons.Attributes["class"] = css.Contains("dimmed") ? css : (css + " dimmed");
		}

		if (!IsPostBack)
		{
			string virtualFolder = "~/V1/Images/AIRandomized";
			string physicalFolder = Server.MapPath(virtualFolder);

			if (Directory.Exists(physicalFolder))
			{
				var files = Directory.GetFiles(physicalFolder)
					.Where(f =>
					{
						string ext = Path.GetExtension(f).ToLowerInvariant();
						//if (UseVideosOnly)
						//	return AllowedVideoExts.Contains(ext);
						return AllowedImageExts.Contains(ext) || AllowedVideoExts.Contains(ext);
					})
					.ToList();

				if (files.Any())
				{
					var rand = new Random(unchecked((int)DateTime.Now.Ticks));
					string chosenPath = files[rand.Next(files.Count)];
					string ext = Path.GetExtension(chosenPath).ToLowerInvariant();

					if (AllowedVideoExts.Contains(ext))
					{
						string videoUrl = ResolveUrl(virtualFolder + "/" + Path.GetFileName(chosenPath));
						string videoHtml =
							"<video class=\"bg-video\" autoplay muted loop playsinline preload=\"auto\">" +
								"<source src=\"" + videoUrl + "\" type=\"video/mp4\">" +
							"</video>";
						BgMedia.Controls.Clear();
						BgMedia.Controls.Add(new LiteralControl(videoHtml));
					}
					else
					{
						string imageUrl = ResolveUrl(virtualFolder + "/" + Path.GetFileName(chosenPath));
						string styleHtml =
							"<style>body { background-image: url('" + imageUrl + "'); }</style>";
						BgMedia.Controls.Clear();
						BgMedia.Controls.Add(new LiteralControl(styleHtml));
					}
				}
			}
		}
	}

	private string GetUserFullName(string userId)
	{
		using (var db = new CrowdReliefDBDataContext()) // replace with your LINQ-to-SQL context
		{
			var profile = (from p in db.Profiles
						   where p.UserId == new Guid(userId)
						   select new { p.Firstname, p.Lastname })
						   .FirstOrDefault();

			if (profile != null)
			{
				return (profile.Firstname + " " + profile.Lastname).Trim();
			}
		}

		return userId; // fallback if no profile record
	}

	private string GetProfilePhoto(string userId)
	{
		string result = profilePhotoFolder + "profilepicture.png";
		using (var db = new CrowdReliefDBDataContext()) // replace with your actual LINQ-to-SQL context
		{
			//Get profile photo
			var profilePhoto = (from ph in db.Photos
								join pr in db.ProfilePhotos on ph.PhotoId equals pr.PhotoId
								where pr.UserId == new Guid(userId)
								orderby ph.CreatedOn descending
								select new { ph.FilenameCropped }).FirstOrDefault();

			if (profilePhoto != null)
			{
				result = profilePhotoFolder + profilePhoto.FilenameCropped;
			}

			// fallback to default
			return result;
		}
	}
}
