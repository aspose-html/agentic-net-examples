// Set IUserAgentService.UserStyleSheet to CSS text, load style.html with that Configuration, and convert to GIF, and save styled.gif.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure input HTML file exists
            string inputPath = "style.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Create configuration and set user style sheet
            var config = new Aspose.Html.Configuration();
            var userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.UserStyleSheet = "body { background: #ffcccc; }";

            // Set image save options for GIF format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Convert HTML to GIF using the configuration
            string outputPath = "styled.gif";
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, config, options, outputPath);

            Console.WriteLine($"Conversion completed successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}