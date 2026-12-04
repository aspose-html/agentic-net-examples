// Set IUserAgentService.UserStyleSheet populated with supplied local mobile.css text and CharSet ISO-8859-1, load mobile.html, convert to PNG, save mobile.png.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample CSS file
            string cssPath = "mobile.css";
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { background: #f0f0f0; }");
            }

            // Prepare sample HTML file
            string htmlPath = "mobile.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Mobile</title></head><body><h1>Hello Mobile</h1></body></html>");
            }

            // Create configuration and set user agent style sheet
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            string cssContent = File.ReadAllText(cssPath);
            userAgent.UserStyleSheet = cssContent;
            // Note: CharSet property is not available in the API, so it is not set.

            // Set image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, "mobile.png");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}