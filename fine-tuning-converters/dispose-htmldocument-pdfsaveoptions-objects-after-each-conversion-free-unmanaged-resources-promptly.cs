// Dispose of HtmlDocument and PdfSaveOptions objects after each conversion to free unmanaged resources promptly.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello Aspose.HTML</h1></body></html>";
            // Output PDF path
            string outputPath = "sample.pdf";

            // Create configuration and enable script execution
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Load HTML from string with the configuration
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(html, config);

            // Prepare PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(doc, options, outputPath);

            // Dispose of the document to free unmanaged resources
            doc.Dispose();

            Console.WriteLine($"Conversion succeeded. PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}