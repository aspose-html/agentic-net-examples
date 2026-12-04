// Convert EPUB to XPS with IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to enforce a dark theme, saving to DarkThemeXps.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string epubPath = "sample.epub";
            string cssPath = "dark-theme.css";
            string outputPath = "DarkThemeXps.xps";

            // Read CSS content for dark theme
            string cssContent = File.ReadAllText(cssPath);

            // Open EPUB file as a stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Create configuration and set user style sheet
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgent.UserStyleSheet = cssContent;

                // Set XPS save options
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

                // Convert EPUB to XPS with dark theme applied
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, configuration, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS with dark theme.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}