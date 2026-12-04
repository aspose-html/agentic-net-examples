// Convert EPUB to XPS with IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to change list bullet styles, saving to ListBulletsXps.xps.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string cssPath = "list-bullets.css";
            string outputPath = "ListBulletsXps.xps";

            // Create a simple CSS file if it does not exist
            if (!System.IO.File.Exists(cssPath))
            {
                string sampleCss = "ul { list-style-type: square; }";
                System.IO.File.WriteAllText(cssPath, sampleCss);
            }

            // Open the EPUB file as a stream
            using (System.IO.Stream epubStream = System.IO.File.OpenRead(epubPath))
            {
                // Create Aspose.HTML configuration
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

                // Obtain the user agent service and set the user style sheet
                Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                string cssContent = System.IO.File.ReadAllText(cssPath);
                userAgent.UserStyleSheet = cssContent;

                // Set up XPS save options
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

                // Convert EPUB to XPS
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, configuration, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}