// Set IUserAgentService.UserStyleSheet to CSS text read from supplied anim.css, load animation.html with that Configuration, and set BackgroundColor to Silver, convert to GIF, and save styled_silver.gif.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure sample CSS file exists
            const string cssPath = "anim.css";
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { margin:0; }");
            }

            // Ensure sample HTML file exists
            const string htmlPath = "animation.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Create configuration and set user style sheet
            var config = new Aspose.Html.Configuration();
            var userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            string cssContent = File.ReadAllText(cssPath);
            userAgentService.UserStyleSheet = cssContent;

            // Load HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Prepare image save options for GIF with silver background
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.BackgroundColor = System.Drawing.Color.Silver;

            // Convert to GIF and save
            const string outputPath = "styled_silver.gif";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}