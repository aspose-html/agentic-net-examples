// Configure a Configuration, retrieve IUserAgentService, set a custom font folder, and render HTML to PDF.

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
            // Define paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string fontsDir = Path.Combine(Directory.GetCurrentDirectory(), "Fonts");
            string inputHtmlPath = Path.Combine(dataDir, "sample.html");
            string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Ensure directories exist
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(fontsDir);

            // Create a minimal HTML file
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1><p>This PDF uses a custom font folder.</p></body></html>";
            File.WriteAllText(inputHtmlPath, htmlContent);

            // Create configuration
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();

            // Retrieve IUserAgentService and set custom font folder
            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsDir);

            // Load HTML document with configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath, config);

            // Convert HTML to PDF
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            Console.WriteLine("PDF conversion completed successfully. Output file: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}