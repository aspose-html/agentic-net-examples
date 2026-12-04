// Set custom page margins of 0.5 inches in PdfSaveOptions before converting a long HTML document to PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string pdfPath = "result.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Long HTML Document</h1><p>This is a sample paragraph to simulate a long HTML document.</p></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Prepare PDF save options with custom margins (0.5 inches on all sides)
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromInches(0.5),
                Aspose.Html.Drawing.Length.FromInches(0.5),
                Aspose.Html.Drawing.Length.FromInches(0.5),
                Aspose.Html.Drawing.Length.FromInches(0.5));

            // Define page size (A4: 8.27 x 11.69 inches)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.27),
                Aspose.Html.Drawing.Length.FromInches(11.69));

            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margin);
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF with the specified options
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine($"PDF successfully created at: {pdfPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}