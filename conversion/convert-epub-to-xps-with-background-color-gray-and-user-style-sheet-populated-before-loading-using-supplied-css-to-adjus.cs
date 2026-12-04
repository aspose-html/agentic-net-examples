// Convert EPUB to XPS with BackgroundColor set to gray and IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to adjust line height, saving to GrayLineHeight.xps.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB and CSS file paths
            string epubPath = "sample.epub";
            string cssPath = "style.css";
            string outputPath = "GrayLineHeight.xps";

            // Ensure CSS file exists with line-height adjustment
            if (!File.Exists(cssPath))
            {
                string defaultCss = "body { line-height: 1.5; }";
                File.WriteAllText(cssPath, defaultCss);
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Create configuration and set user style sheet
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgent.UserStyleSheet = cssContent;

                // Set XPS save options with gray background
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.Gray;

                // Perform conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, configuration, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS with gray background and custom line height.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion: " + ex.Message);
        }
    }
}