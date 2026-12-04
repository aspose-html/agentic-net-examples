// Convert supplied local HTML to PNG using a configured local font folder through IUserAgentService.FontsSettings.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML file and output PNG file paths
            string inputHtmlPath = "sample.html";
            string outputPngPath = "output.png";
            string fontsFolderPath = "fonts";

            // Ensure the fonts folder exists (can be empty for this example)
            if (!Directory.Exists(fontsFolderPath))
            {
                Directory.CreateDirectory(fontsFolderPath);
            }

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                using (var writer = new StreamWriter(inputHtmlPath))
                {
                    writer.WriteLine("<!DOCTYPE html>");
                    writer.WriteLine("<html>");
                    writer.WriteLine("<head><meta charset=\"UTF-8\"><title>Sample</title></head>");
                    writer.WriteLine("<body>");
                    writer.WriteLine("<p style=\"font-family: 'CustomFont'; font-size: 24px;\">Hello, Aspose.HTML!</p>");
                    writer.WriteLine("</body>");
                    writer.WriteLine("</html>");
                }
            }

            // Create Aspose.HTML configuration
            var configuration = new Aspose.Html.Configuration();

            // Get the user agent service and configure the fonts lookup folder
            var userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolderPath, true);

            // Load the HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(inputHtmlPath, configuration);

            // Set image save options for PNG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPngPath);

            Console.WriteLine("Conversion completed successfully. PNG saved to: " + outputPngPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}