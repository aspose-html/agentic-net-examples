// Load banner.html using HTMLDocument, set format to GIF, apply CSS text read from supplied local banner.css through IUserAgentService.UserStyleSheet before loading, set HorizontalResolution to 150 DPI, convert and save css_150.gif.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "banner.html";
            string cssPath = "banner.css";
            string outputPath = "css_150.gif";

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Create configuration and set user style sheet
            Aspose.Html.Configuration config = Aspose.Html.Configuration.Create();
            Aspose.Html.Services.IUserAgentService userAgent = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgent.UserStyleSheet = cssContent;

            // Load HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Set image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            // Convert and save
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}