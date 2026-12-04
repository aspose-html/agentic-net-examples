// Set IUserAgentService.CharSet ISO-8859-1 and enable sandbox Images, load isoImage.html, convert to PNG, save isoNoImages.png.

using System;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Services;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "isoImage.html";
            string outputPath = "isoNoImages.png";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><meta charset=\"ISO-8859-1\"></head><body><h1>Sample</h1></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Configure services: set charset and enable Images sandbox
            var config = new Aspose.Html.Configuration();
            config.Security = Aspose.Html.Sandbox.Images;
            var userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.CharSet = "ISO-8859-1";

            // Load the HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Set image conversion options (PNG format)
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTML to PNG and save
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}