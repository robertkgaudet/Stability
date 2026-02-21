using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Lifetime;
using System.Web.Script.Serialization;
using System.Web.Services;

public partial class www_NewMemberByCounty : System.Web.UI.Page
{
	protected void Page_Load(object sender, EventArgs e)
	{
		if (!IsPostBack)
		{
			//Splits the us-counties.json file into states.
			//string source = Server.MapPath("~/GeoJson/us-counties.json");
			//string output = Server.MapPath("~/GeoJson/");
			//GeoJsonSplitter.SplitByState(source, output);
		}
	}

	[WebMethod]
	public static string GetAffiliatedCountyList()
	{
		CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
		
		Guid parentOrganizationId = new Guid("a72e582d-4f3b-4a1c-beee-f6485f74ec80"); //DEV
		//Guid parentOrganizationId = new Guid("0a574d03-8788-4998-8470-76658e04f672"); // PROD

		var childOrganizations = dc.Organizations
			.Where(o => o.ParentOrganizationId == parentOrganizationId)
			.Select(o => o.OrganizationId)
			.ToList();

		if (!childOrganizations.Any())
			childOrganizations.Add(parentOrganizationId);

		var counties = from ol in dc.OrganizationLocations
					   join c in dc.Counties on ol.CountyId equals c.CountyId
					   join s in dc.USStates on c.StateId equals s.StatesId
					   join o in dc.Organizations on ol.OrganizationId equals o.OrganizationId
					   where childOrganizations.Contains(ol.OrganizationId) && ol.IsActive
					   select new
					   {
						   CountyName = c.Name,
						   StateName = s.Name,
						   OrganizationName = o.Name,
						   o.URLFriendlyName,
						   o.OrganizationId
					   };

		var orgColorMap = AssignColorsToOrgs(counties.Select(c => c.OrganizationId));

		var grouped = counties
			.GroupBy(x => x.StateName)
			.Select(g => new
			{
				StateName = g.Key,
				Counties = g.Select(x => new
				{
					x.CountyName,
					x.OrganizationName,
					x.URLFriendlyName,
					Color = orgColorMap[x.OrganizationId]
				}).ToList()
			}).ToList();

		return JsonConvert.SerializeObject(grouped);
	}

	public class RgbColor
	{
		public int R;
		public int G;
		public int B;

		public RgbColor(int r, int g, int b)
		{
			R = r;
			G = g;
			B = b;
		}

		public string ToHex()
		{
			return string.Format("#{0:X2}{1:X2}{2:X2}", R, G, B);
		}
	}

	private static Dictionary<Guid, string> AssignColorsToOrgs(IEnumerable<Guid> organizationIds)
	{
		var uniqueIds = organizationIds.Distinct().ToList();
		var palette = ColorUtils.GenerateColorPalette(uniqueIds.Count);

		var colorMap = new Dictionary<Guid, string>();
		for (int i = 0; i < uniqueIds.Count; i++)
		{
			colorMap[uniqueIds[i]] = palette[i];
		}

		return colorMap;
	}

	public static class ColorUtils
	{
		public static List<string> GenerateColorPalette(int count)
		{
			var colors = new List<string>();
			double goldenRatioConjugate = 0.618033988749895;
			double h = 0;

			for (int i = 0; i < count; i++)
			{
				h += goldenRatioConjugate;
				h %= 1;

				var rgb = HslToRgb(h, 0.5, 0.6);
				colors.Add(rgb.ToHex());
			}

			return colors;
		}

		public static RgbColor HslToRgb(double h, double s, double l)
		{
			double r, g, b;

			if (s == 0)
			{
				r = g = b = l;
			}
			else
			{
				double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
				double p = 2 * l - q;
				r = Hue2Rgb(p, q, h + 1.0 / 3.0);
				g = Hue2Rgb(p, q, h);
				b = Hue2Rgb(p, q, h - 1.0 / 3.0);
			}

			return new RgbColor((int)(r * 255), (int)(g * 255), (int)(b * 255));
		}

		private static double Hue2Rgb(double p, double q, double t)
		{
			if (t < 0) t += 1;
			if (t > 1) t -= 1;
			if (t < 1.0 / 6.0) return p + (q - p) * 6 * t;
			if (t < 1.0 / 2.0) return q;
			if (t < 2.0 / 3.0) return p + (q - p) * (2.0 / 3.0 - t) * 6;
			return p;
		}
	}
}
