// Convert HTML to PNG after injecting custom JavaScript that modifies the DOM for dynamic content.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = "<!DOCTYPE html><html><head></head><body><div id='content'>Original</div></body></html>";

            // Create configuration and set JavaScript timeout
            var configuration = new Aspose.Html.Configuration();
            var runtimeService = configuration.GetService<Aspose.Html.Services.IRuntimeService>();
            runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(10);

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(html, "about:blank", configuration);

            // Inject custom JavaScript that modifies the DOM
            var script = (Aspose.Html.HTMLScriptElement)document.CreateElement("script");
            script.TextContent = "document.getElementById('content').innerHTML = 'Modified by JS';";
            var head = (Aspose.Html.HTMLHeadElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(script);

            // Define output path
            string outputPath = "output.png";

            // Set image save options for PNG format
            var saveOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert the modified HTML document to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, saveOptions, outputPath);

            Console.WriteLine("Conversion completed successfully. Output file: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}