// Convert EPUB to XPS with BackgroundColor orange and IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to set table borders, saving to TableBordersXps.xps.

using System;
using System.IO;
using Aspose.Html;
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
            string epubPath = "sample.epub";
            string cssPath = "tableBorders.css";
            string outputPath = "TableBordersXps.xps";

            // Create a minimal CSS file if it does not exist
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "table, th, td { border: 1px solid black; border-collapse: collapse; }");
            }

            // Create a placeholder EPUB file if it does not exist
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Load EPUB stream
            using (Stream stream = File.OpenRead(epubPath))
            {
                // Load CSS content
                string cssContent = File.ReadAllText(cssPath);

                // Configure user agent with custom stylesheet
                Configuration configuration = new Configuration();
                IUserAgentService userAgent = (IUserAgentService)configuration.GetService(typeof(IUserAgentService));
                userAgent.UserStyleSheet = cssContent;

                // Set XPS save options with orange background
                XpsSaveOptions options = new XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.Orange;

                // Perform conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}