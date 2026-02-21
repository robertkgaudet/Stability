using System;
using System.Web;
using System.Web.UI;

namespace Stability
{
	public partial class QrCodeControl : UserControl
	{
		/// <summary>
		/// The URL that should be encoded into a QR code.
		/// If not set, defaults to the current page's full URL.
		/// </summary>
		public string Url { get; set; }

		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);

			// Use current page URL if none provided
			string targetUrl = !string.IsNullOrWhiteSpace(Url)
				? Url
				: HttpContext.Current.Request.Url.AbsoluteUri;

			// Build the handler endpoint
			string handlerUrl = ResolveUrl("/V1/Handlers/QrHandler.ashx") + "?url=" + targetUrl;

			// Set image source
			QrImage.ImageUrl = handlerUrl;
			QrImage.AlternateText = "QR Code for " + targetUrl;
		}
	}
}
