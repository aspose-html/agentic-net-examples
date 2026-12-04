// Convert EPUB to DOCX with custom IUserAgentService.UserStyleSheet populated before loading with supplied CSS text that changes heading colors, saving to HeadingColor.docx.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input EPUB file path
            string epubPath = "sample.epub";
            // CSS file path containing heading color styles
            string cssPath = "style.css";
            // Output DOCX file path
            string outputPath = "HeadingColor.docx";

            // Ensure CSS file exists (create a sample if missing)
            if (!File.Exists(cssPath))
            {
                string sampleCss = "h1 { color: red; } h2 { color: blue; } h3 { color: green; }";
                File.WriteAllText(cssPath, sampleCss);
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Create configuration and set custom user style sheet
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            // Prepare DOCX save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Open EPUB stream and perform conversion
            using (System.IO.Stream stream = System.IO.File.OpenRead(epubPath))
            {
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}