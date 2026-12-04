// Convert supplied EPUB to XPS with a light-blue background and supplied local CSS defining borders applied before loading through IUserAgentService.UserStyleSheet on the converter Configuration.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input EPUB file path
            string epubPath = "sample.epub";
            // CSS file path defining borders
            string cssPath = "style.css";
            // Output XPS file path
            string outputPath = "output.xps";

            // Ensure input files exist (create minimal placeholders if needed)
            if (!File.Exists(epubPath))
            {
                // Create an empty EPUB file as placeholder
                File.WriteAllBytes(epubPath, new byte[0]);
            }
            if (!File.Exists(cssPath))
            {
                // Sample CSS that adds a border to all elements
                File.WriteAllText(cssPath, "* { border: 1px solid black; }");
            }

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Read CSS content
                string cssContent = File.ReadAllText(cssPath);

                // Create configuration and set user style sheet
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgent.UserStyleSheet = cssContent;

                // Set XPS save options with light-blue background
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.LightBlue;

                // Perform conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, configuration, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS with light-blue background.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}