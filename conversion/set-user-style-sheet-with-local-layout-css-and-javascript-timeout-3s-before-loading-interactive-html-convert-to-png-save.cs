// Set IUserAgentService.UserStyleSheet populated with supplied local layout.css text and IRuntimeService.JavaScriptTimeout = TimeSpan.FromSeconds(3) before loading, load interactive.html, convert to PNG, save layoutTimeout.png.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string layoutCssPath = "layout.css";
            string htmlPath = "interactive.html";
            string outputPath = "layoutTimeout.png";

            // Create minimal sample files if they do not exist
            if (!File.Exists(layoutCssPath))
            {
                File.WriteAllText(layoutCssPath, "body { background-color: #f0f0f0; }");
            }

            if (!File.Exists(htmlPath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Interactive Test</title>
    <script>
        // Simple script to test timeout (runs quickly)
        console.log('Script executed');
    </script>
</head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
    <p>This is a test page.</p>
</body>
</html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Create configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Set JavaScript timeout
            Aspose.Html.Services.IRuntimeService runtimeService = configuration.GetService<Aspose.Html.Services.IRuntimeService>();
            runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(3);

            // Load and set user style sheet
            Aspose.Html.Services.IUserAgentService userAgentService = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            string cssText = File.ReadAllText(layoutCssPath);
            userAgentService.UserStyleSheet = cssText;

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Prepare image save options for PNG
            Aspose.Html.Saving.ImageSaveOptions imageOptions = new Aspose.Html.Saving.ImageSaveOptions();
            imageOptions.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, imageOptions, outputPath);

            Console.WriteLine($"Conversion completed. Image saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}