// Convert EPUB to DOCX with IUserAgentService.UserStyleSheet populated before loading with supplied CSS text to replace default fonts with Arial, saving to ArialFont.docx.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string sourcePath = "sample.epub";
            // CSS file path containing Arial font replacement
            string cssPath = "style.css";
            // Output DOCX file path
            string outputPath = "ArialFont.docx";

            // Ensure sample files exist (minimal placeholders)
            if (!File.Exists(sourcePath))
            {
                // Create an empty EPUB file placeholder
                File.WriteAllBytes(sourcePath, new byte[0]);
            }
            if (!File.Exists(cssPath))
            {
                // Create CSS that forces Arial font
                File.WriteAllText(cssPath, "body { font-family: Arial, sans-serif; }");
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Open EPUB stream
            Stream stream = File.OpenRead(sourcePath);

            // Create configuration and set user style sheet
            Configuration configuration = new Configuration();
            IUserAgentService userAgent = (IUserAgentService)configuration.GetService(typeof(IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            // Prepare DOCX save options
            DocSaveOptions options = new DocSaveOptions();
            options.DocumentFormat = DocumentFormat.DOCX;

            // Convert EPUB to DOCX with the custom configuration
            Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}