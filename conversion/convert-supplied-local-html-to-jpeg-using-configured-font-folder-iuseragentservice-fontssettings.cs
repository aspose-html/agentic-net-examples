// Convert supplied local HTML to JPEG using a configured local font folder through IUserAgentService.FontsSettings.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string inputHtmlPath = "sample.html";
            string outputJpegPath = "output.jpg";
            string fontsFolder = "fonts";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><p style='font-family:CustomFont;'>Hello World</p></body></html>";
                File.WriteAllText(inputHtmlPath, htmlContent);
            }

            // Ensure the fonts folder exists (can be empty)
            if (!Directory.Exists(fontsFolder))
            {
                Directory.CreateDirectory(fontsFolder);
            }

            // Configure Aspose.HTML with a custom fonts lookup folder
            var configuration = new Aspose.Html.Configuration();
            var userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder, true);

            // Load the local HTML document using the configuration
            var document = new Aspose.Html.HTMLDocument(inputHtmlPath, configuration);

            // Set image save options for JPEG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Convert HTML to JPEG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputJpegPath);

            Console.WriteLine("HTML has been successfully converted to JPEG.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}