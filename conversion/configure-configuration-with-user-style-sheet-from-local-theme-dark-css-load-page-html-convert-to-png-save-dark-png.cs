// Configure Configuration with IUserAgentService.UserStyleSheet populated with supplied local theme-dark.css text, load page.html, convert to PNG, save dark.png.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure sample CSS file exists
            string cssPath = "theme-dark.css";
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { background-color: #000; color: #fff; }");
            }

            // Ensure sample HTML file exists
            string htmlPath = "page.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Create configuration and set user style sheet
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgent.UserStyleSheet = cssContent;

            // Prepare image save options for PNG
            Aspose.Html.Saving.ImageSaveOptions imageOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTML to PNG using the configuration
            string outputPath = "dark.png";
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, configuration, imageOptions, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}