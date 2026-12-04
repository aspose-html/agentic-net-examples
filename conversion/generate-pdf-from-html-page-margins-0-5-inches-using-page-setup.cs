// Generate a PDF from HTML with page margins set to 0.5 inches using PdfSaveOptions.PageSetup.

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
            string htmlPath = "input.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><h1>Hello, PDF!</h1></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Configure PDF save options with 0.5 inch margins
            PdfSaveOptions options = new PdfSaveOptions();

            Size pageSize = new Size(
                Length.FromInches(8.5),
                Length.FromInches(11));

            Margin margin = new Margin(
                Length.FromInches(0.5),
                Length.FromInches(0.5),
                Length.FromInches(0.5),
                Length.FromInches(0.5));

            Page page = new Page(pageSize, margin);
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine("PDF generated at: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}