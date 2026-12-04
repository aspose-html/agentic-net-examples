// Convert EPUB to XPS with IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to set background images, saving to CssBgImage.xps.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string cssPath = "style.css";
            string outputPath = "CssBgImage.xps";

            // Ensure CSS file exists
            if (!System.IO.File.Exists(cssPath))
            {
                System.IO.File.WriteAllText(cssPath, "body { background-image: url('background.png'); }");
            }

            // Read CSS content
            string cssContent = System.IO.File.ReadAllText(cssPath);

            // Open EPUB stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(epubPath))
            {
                // Create configuration and set user style sheet
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgent.UserStyleSheet = cssContent;

                // Set XPS save options
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

                // Convert EPUB to XPS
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