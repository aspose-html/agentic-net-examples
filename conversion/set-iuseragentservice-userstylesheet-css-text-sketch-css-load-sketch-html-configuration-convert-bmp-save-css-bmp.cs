// Set IUserAgentService.UserStyleSheet to CSS text read from supplied sketch.css, load sketch.html with that Configuration, and convert to BMP, and save css_bmp.bmp.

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
            // Read CSS content from file
            string cssPath = "sketch.css";
            string cssContent = File.ReadAllText(cssPath);

            // Prepare configuration with custom user style sheet
            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                IUserAgentService userAgent = config.GetService<IUserAgentService>();
                userAgent.UserStyleSheet = cssContent;

                // Set image save options for BMP format
                ImageSaveOptions imageOptions = new ImageSaveOptions(ImageFormat.Bmp);

                // Convert HTML to BMP using the configuration
                string htmlPath = "sketch.html";
                string outputPath = "css_bmp.bmp";
                Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, config, imageOptions, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}