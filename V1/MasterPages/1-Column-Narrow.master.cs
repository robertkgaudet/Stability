using Braintree;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class V1_MasterPages_1_Column_Narrow : System.Web.UI.MasterPage
{
	public string _pageName = string.Empty;
	public string _url = string.Empty;
	public string _coverImageFile = "";
	public string _description = string.Empty;

	protected void Page_Load(object sender, EventArgs e)
	{
		string causePhotoFolder = System.Configuration.ConfigurationManager.AppSettings["causePhotoFolder"].ToString();
		_coverImageFile = causePhotoFolder + "Stability_Cover_V3.jpg";

		//fbImageType.Attributes.Add("content", HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + HttpContext.Current.Request.ApplicationPath + FbImage);
	}
	public string CoverImageFile
	{
		get
		{
			return _coverImageFile;
		}
		set
		{
			_coverImageFile = value;
		}
	}
	public string PageName
	{
		get
		{
			return _pageName;
		}
		set
		{
			_pageName = value;
		}
	}
	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
		}
	}
}