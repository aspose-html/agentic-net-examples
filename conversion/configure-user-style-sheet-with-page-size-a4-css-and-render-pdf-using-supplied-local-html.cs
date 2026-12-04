// Using supplied local HTML, configure UserAgentService.UserStyleSheet with @page size A4 CSS and render PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Create configuration and set UserAgentService UserStyleSheet for A4 page size
            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
                userAgentService.UserStyleSheet = "@page { size: A4; margin: 1cm; }";

                // Load the HTML document with the configuration
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config))
                {
                    // Set PDF save options
                    Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                    // Convert HTML to PDF
                    Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);
                }
            }

            System.Console.WriteLine("PDF conversion completed successfully. Output file: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}