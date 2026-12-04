// Render supplied local HTML to PNG after configuring a supplied local font lookup folder through IUserAgentService.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string htmlPath = "sample.html";
            string outputPath = "output.png";
            string fontsFolder = "fonts";

            // Ensure the fonts folder exists (can be empty for this example)
            System.IO.Directory.CreateDirectory(fontsFolder);

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><style>@font-face{font-family:'MyFont';src:url('fonts/MyFont.ttf');}</style></head><body><p style='font-family:MyFont;'>Hello, world!</p></body></html>";
                System.IO.File.WriteAllText(htmlPath, htmlContent);
            }

            // Configure Aspose.HTML with a custom fonts lookup folder
            var configuration = new Aspose.Html.Configuration();
            var userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder, true);

            // Load the HTML document using the configuration
            var document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Set up image save options (PNG format)
            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("HTML has been rendered to PNG successfully: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}