// Convert EPUB to XPS and apply custom IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to adjust paragraph spacing, saving to CssParagraph.xps.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string epubPath = "sample.epub";
            // CSS file path containing custom paragraph spacing
            string cssPath = "style.css";
            // Output XPS file path
            string outputPath = "CssParagraph.xps";

            // Ensure a minimal CSS file exists (optional)
            if (!System.IO.File.Exists(cssPath))
            {
                System.IO.File.WriteAllText(cssPath, "p { margin-top: 10px; margin-bottom: 10px; }");
            }

            // Open EPUB stream
            System.IO.Stream stream = System.IO.File.OpenRead(epubPath);
            // Read CSS content
            string cssContent = System.IO.File.ReadAllText(cssPath);

            // Create configuration and set custom user style sheet
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            // Set XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);

            Console.WriteLine("EPUB successfully converted to XPS with custom CSS.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}