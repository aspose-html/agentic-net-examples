// Calculate point size from pixel values to adjust font sizes dynamically in generated PDFs.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define pixel value for font size
            double fontPixels = 16.0;
            const double ppi = 96.0;
            double fontPoints = fontPixels * 72.0 / ppi;

            Console.WriteLine($"Font size: {fontPixels} pixels = {fontPoints:F2} points.");

            // Prepare HTML content with dynamic font size
            string htmlContent = $"<html><head><style>body {{ font-size: {fontPoints:F2}pt; }}</style></head><body><p>This text uses {fontPoints:F2}pt font size derived from {fontPixels}px.</p></body></html>";

            // Create HTMLDocument from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Convert to PDF
            string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");
            Aspose.Html.Converters.Converter.ConvertHTML(document, new Aspose.Html.Saving.PdfSaveOptions(), outputPdf);

            Console.WriteLine($"PDF generated at: {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}