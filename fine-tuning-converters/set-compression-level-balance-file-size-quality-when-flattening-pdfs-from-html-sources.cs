// Set PdfSaveOptions.CompressionLevel to balance file size and quality when flattening PDFs from HTML sources.

using System;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1><p>This PDF is generated from HTML.</p></body></html>";
            // Base URI for the HTML document (required for inline content)
            Aspose.Html.Url baseUri = new Aspose.Html.Url("about:blank");

            // Load HTML into a document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            // Adjust JPEG quality to balance file size and quality (CompressionLevel is not available)
            options.JpegQuality = 80;

            // Output PDF path
            string outputPath = "output.pdf";

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF successfully created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}