// Set IUserAgentService.UserStyleSheet to CSS text read from supplied anim.css, load animation.html with that Configuration, and set BackgroundColor to Gold, convert to GIF, and save styled_gold.gif.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample CSS file if it does not exist
            string cssPath = "anim.css";
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { background: red; }");
            }

            // Prepare sample HTML file if it does not exist
            string htmlPath = "animation.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head></head><body><h1>Sample Animation</h1></body></html>");
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Configure user agent service with the CSS stylesheet
            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                Aspose.Html.Services.IUserAgentService service = config.GetService<Aspose.Html.Services.IUserAgentService>();
                service.UserStyleSheet = cssContent;

                // Load the HTML document with the configuration
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

                // Set up image save options for GIF with gold background
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.BackgroundColor = System.Drawing.Color.Gold;

                // Convert HTML to GIF
                string outputPath = "styled_gold.gif";
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}