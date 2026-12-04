// Set IUserAgentService.UserStyleSheet to CSS text read from supplied banner.css, load banner.html with that Configuration, and set BackgroundColor to Navy, convert to GIF, and save navy_css.gif.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string cssPath = "banner.css";
            string htmlPath = "banner.html";
            string outputPath = "navy_css.gif";

            // Ensure CSS file exists
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { margin: 0; }");
            }

            // Ensure HTML file exists
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"banner.css\"></head><body><h1>Sample Banner</h1></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Read CSS text
            string cssText = File.ReadAllText(cssPath);

            // Create configuration and set user style sheet
            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
                userAgentService.UserStyleSheet = cssText;

                // Load HTML document with the configuration
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

                // Prepare image save options for GIF with navy background
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.BackgroundColor = System.Drawing.Color.Navy;

                // Convert HTML to GIF
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}