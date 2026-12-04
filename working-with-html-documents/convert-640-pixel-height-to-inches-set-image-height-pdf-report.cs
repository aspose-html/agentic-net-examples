// Convert 640 pixel height to inches and use the value to set image height in a PDF report.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal PNG image file
            string imagePath = "sample.png";
            if (!File.Exists(imagePath))
            {
                byte[] pngData = Convert.FromBase64String(
                    "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=");
                File.WriteAllBytes(imagePath, pngData);
            }

            // Convert 640 pixels to inches (assuming 96 PPI)
            double pixels = 640.0;
            const double ppi = 96.0;
            double inches = pixels / ppi;
            Aspose.Html.Drawing.Length length = Aspose.Html.Drawing.Length.FromInches(inches);
            Console.WriteLine($"Pixel height: {pixels} px = {inches:F4} inches");

            // Build HTML content with the image height set using the calculated inches
            string htmlContent = $"<html><body>" +
                                 $"<img src=\"{imagePath}\" style=\"height:{inches}in;\" />" +
                                 $"</body></html>";

            // Load HTML document from the inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set up PDF save options
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            string outputPdf = "report.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdf);

            Console.WriteLine($"PDF report generated: {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}