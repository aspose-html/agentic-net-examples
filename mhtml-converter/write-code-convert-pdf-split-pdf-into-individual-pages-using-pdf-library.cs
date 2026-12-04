// Write code to convert PDF and then split the PDF into individual pages using a PDF library.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a simple HTML file as input
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Sample Page</h1><p>This is a test.</p></body></html>");

            // Define output PDF path
            string pdfPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Set PDF save options
            PdfSaveOptions options = new PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, pdfPath);
            Console.WriteLine($"HTML converted to PDF: {pdfPath}");

            // NOTE: Splitting a PDF into individual pages is not supported by Aspose.HTML.
            // To split PDFs, a dedicated PDF library such as Aspose.PDF would be required.
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}