// Set IRuntimeService.JavaScriptTimeout to TimeSpan.FromSeconds(2) before loading, load fast.html, convert to PNG, save fast.png.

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
            string htmlPath = "fast.html";
            string outputPath = "fast.png";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<html><body><h1>Fast</h1></body></html>");
            }

            // Configure runtime service with JavaScript timeout
            var configuration = new Aspose.Html.Configuration();
            var runtimeService = configuration.GetService<Aspose.Html.Services.IRuntimeService>();
            runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(2);

            // Load the HTML document using the configuration
            var document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Set image save options for PNG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTML to PNG and save to file
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}