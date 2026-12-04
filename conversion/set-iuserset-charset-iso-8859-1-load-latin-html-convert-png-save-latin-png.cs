// Set IUserAgentService.CharSet to ISO-8859-1, load latin.html, convert to PNG, save latin.png.

using System;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "latin.html";
            string outputPath = "latin.png";

            // Create configuration and set user agent charset
            var configuration = new Aspose.Html.Configuration();
            var userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.CharSet = "ISO-8859-1";

            // Load the HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Configure image save options for PNG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTML to PNG and save
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}