// Convert an EPUB file to XPS and embed custom CSS during conversion using XpsSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input EPUB file path
            string sourcePath = "sample.epub";
            // Output XPS file path
            string outputPath = "output.xps";
            // Custom CSS file path
            string cssPath = "custom.css";

            // Ensure the CSS file exists; create a minimal one if not
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { font-family: Arial; }");
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Create configuration and set custom CSS as user style sheet
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            // Create XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            // Open EPUB file stream
            using (Stream epubStream = File.OpenRead(sourcePath))
            {
                // Convert EPUB to XPS with custom CSS
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, configuration, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS with custom CSS.");
            Console.WriteLine($"Output file: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}