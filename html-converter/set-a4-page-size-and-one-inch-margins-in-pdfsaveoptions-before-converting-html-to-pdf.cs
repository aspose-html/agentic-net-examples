// Set A4 page size and one‑inch margins in PdfSaveOptions before converting HTML to PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");

            // Load HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Configure PDF save options with A4 size and 1-inch margins
            PdfSaveOptions options = new PdfSaveOptions();

            Size pageSize = new Size(
                Length.FromInches(8.27),   // Width of A4 in inches
                Length.FromInches(11.69)   // Height of A4 in inches
            );

            Margin pageMargin = new Margin(
                Length.FromInches(1.0), // Left
                Length.FromInches(1.0), // Top
                Length.FromInches(1.0), // Right
                Length.FromInches(1.0)  // Bottom
            );

            Page page = new Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF
            string pdfPath = "output.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine("PDF conversion completed successfully. Output: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}