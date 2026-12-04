// Convert HTML to PNG with custom CSS font fallback to ensure text renders when primary font missing.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare fonts lookup folder (place fallback fonts here)
            string fontsFolder = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "fonts");
            if (!System.IO.Directory.Exists(fontsFolder))
                System.IO.Directory.CreateDirectory(fontsFolder);

            // Create Aspose.HTML configuration and set fonts lookup folder
            var configuration = new Aspose.Html.Configuration();
            var userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder, true);

            // Sample HTML that uses a primary font with fallback fonts
            string htmlContent = "<!DOCTYPE html><html><head><style>body{font-family:'PrimaryFont','Arial',sans-serif;}</style></head><body><p>Hello, world with font fallback!</p></body></html>";

            // Write HTML to a temporary file (required for configuration-based loading)
            string htmlFilePath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "sample.html");
            System.IO.File.WriteAllText(htmlFilePath, htmlContent);

            // Load HTML document with the custom configuration
            var document = new Aspose.Html.HTMLDocument(htmlFilePath, configuration);

            // Set up image save options for PNG
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.UseAntialiasing = true;

            // Output PNG path
            string outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output.png");

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed. PNG saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}