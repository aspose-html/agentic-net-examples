// Configure PdfSaveOptions to embed a custom JavaScript action that opens a URL when the PDF is opened.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML input
            string inputPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1></body></html>";
            File.WriteAllText(inputPath, htmlContent);

            // Define output PDF path
            string outputPath = "output.pdf";

            // Configure PDF save options
            PdfSaveOptions pdfOptions = new PdfSaveOptions();

            // Note: Aspose.HTML does not provide a direct property to embed
            // JavaScript actions that execute when the PDF is opened.
            // Such functionality is not supported via PdfSaveOptions.

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, pdfOptions, outputPath);

            Console.WriteLine("PDF conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}