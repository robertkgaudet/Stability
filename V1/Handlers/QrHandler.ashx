<%@ WebHandler Language="C#" Class="QrHandler" %>

using System;
using System.Text;
using System.Web;
using System.Configuration;
using System.Net.Http;

public class QrHandler : IHttpHandler
{
    private static readonly HttpClient client = new HttpClient();
    private static readonly string ApiUrl = "https://api.qr-code-generator.com/v1/create";
    private static readonly string AccessToken = ConfigurationManager.AppSettings["qr-code-generator-key"];

    public void ProcessRequest(HttpContext context)
    {
        string url = context.Request["url"];
        if (string.IsNullOrWhiteSpace(url))
        {
            context.Response.StatusCode = 400;
            context.Response.Write("URL is required");
            return;
        }

        // Create a unique file path for caching
        string cachePath = GetCachePath(url);
        if (System.IO.File.Exists(cachePath))
        {
            // Serve cached QR
            context.Response.ContentType = "image/svg+xml";
            context.Response.WriteFile(cachePath);
            return;
        }

        // Generate a new QR code
        var result = GenerateQrSync(url);
        if (result == null)
        {
            context.Response.StatusCode = 500;
            context.Response.Write("Failed to generate QR code");
            return;
        }

        // Save to disk for future reuse
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(cachePath));
        System.IO.File.WriteAllBytes(cachePath, result);

        // Serve response
        context.Response.ContentType = "image/svg+xml";
        context.Response.BinaryWrite(result);
    }

    private string GetCachePath(string url)
    {
        // Simple hash-based filename
        var hash = url.GetHashCode().ToString("X");
        return HttpContext.Current.Server.MapPath("~/V1/QrCodes/" + hash + ".svg");
    }

    private byte[] GenerateQrSync(string url)
    {
        var json = string.Format(
            "{{ \"frame_name\": \"no-frame\", \"qr_code_text\": \"{0}\", \"image_format\": \"SVG\" }}",
            url.Replace("\"", "\\\"")
        );

        using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
        {
            // Force synchronous call
            var response = client.PostAsync(ApiUrl + "?access-token=" + AccessToken, content).Result;

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return response.Content.ReadAsByteArrayAsync().Result;
        }
    }

    public bool IsReusable { get { return false; } }
}
