// Set FontsSettings to include both system and custom font folders before rendering to PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define system and custom font folders
            string systemFontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string customFontsFolder = Path.Combine(Directory.GetCurrentDirectory(), "CustomFonts");
            Directory.CreateDirectory(customFontsFolder);

            // Create Aspose.HTML configuration and set font lookup folders
            var configuration = new Aspose.Html.Configuration();
            var userAgentService = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(systemFontsFolder);
            userAgentService.FontsSettings.SetFontsLookupFolder(customFontsFolder);

            // Prepare a simple HTML file
            string htmlFilePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"><title>Sample</title></head><body><p>Hello, Aspose.HTML!</p></body></html>";
            File.WriteAllText(htmlFilePath, htmlContent);

            // Load the HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(htmlFilePath, configuration);

            // Set PDF save options
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Define output PDF path
            string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            Console.WriteLine("PDF conversion completed successfully. Output file: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}