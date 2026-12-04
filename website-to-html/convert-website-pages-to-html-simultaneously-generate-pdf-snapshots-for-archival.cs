// Convert website pages to HTML and simultaneously generate PDF snapshots for archival purposes.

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
            // Input URL of the web page to archive
            string url = "https://example.com";

            // Output directory and file paths
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string htmlOutputPath = Path.Combine(outputDir, "page.html");
            string pdfOutputPath = Path.Combine(outputDir, "page.pdf");

            // Load the web page
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url);

            // Save the HTML snapshot
            document.Save(htmlOutputPath);

            // Convert to PDF snapshot
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, pdfOutputPath);

            Console.WriteLine("HTML saved to: " + htmlOutputPath);
            Console.WriteLine("PDF saved to: " + pdfOutputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}