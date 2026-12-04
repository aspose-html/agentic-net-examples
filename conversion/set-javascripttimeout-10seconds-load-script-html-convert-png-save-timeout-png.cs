// Set IRuntimeService.JavaScriptTimeout to TimeSpan.FromSeconds(10) before loading, load script.html, convert to PNG, save timeout.png.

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
            // Define input and output paths
            string htmlPath = "script.html";
            string outputPath = "timeout.png";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><script>console.log('Hello');</script></body></html>";
                File.WriteAllText(htmlPath, minimalHtml);
            }

            // Configure runtime service with JavaScript timeout
            var configuration = new Aspose.Html.Configuration();
            var runtimeService = configuration.GetService<Aspose.Html.Services.IRuntimeService>();
            runtimeService.JavaScriptTimeout = System.TimeSpan.FromSeconds(10);

            // Load the HTML document with the configured settings
            var document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Set up image save options for PNG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}