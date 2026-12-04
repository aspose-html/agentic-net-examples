// Apply a custom DPI of 200 when rendering HTML to PDF to improve image clarity.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string html = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, html);
            }

            // Load HTML content
            string htmlContent = File.ReadAllText(inputPath);
            string baseUri = new Uri(Path.GetFullPath(inputPath)).AbsoluteUri;

            // Create HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Configure PDF save options with custom DPI
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            // Define output PDF path
            string outputPath = "output.pdf";

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF generated at: " + Path.GetFullPath(outputPath));
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}