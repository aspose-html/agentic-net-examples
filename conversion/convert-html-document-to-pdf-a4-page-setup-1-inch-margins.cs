// Convert an HTMLDocument to PDF while setting PdfSaveOptions.PageSetup for A4 size with 1-inch margins.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Configure PDF save options with A4 size and 1-inch margins
            PdfSaveOptions options = new PdfSaveOptions();

            // A4 size: 8.27 x 11.69 inches (approx)
            Size pageSize = new Size(
                Length.FromInches(8.27f),
                Length.FromInches(11.69f)
            );

            // 1-inch margins on all sides
            Margin pageMargin = new Margin(
                Length.FromInches(1f),
                Length.FromInches(1f),
                Length.FromInches(1f),
                Length.FromInches(1f)
            );

            Page page = new Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}