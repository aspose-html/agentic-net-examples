// Load HTML from a string containing Unicode characters, set appropriate encoding, and render to PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // HTML content with Unicode characters
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"></head><body><p>Unicode test: Привет, 你好, 🌍</p></body></html>";

            // Load HTML from string (inline content) with a dummy base URI
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // PDF save options (default settings)
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Output PDF file path
            string outputPath = "output.pdf";

            // Convert HTML document to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF successfully created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}