// Convert pixel dimensions to points and apply them to line‑height settings in PDF text rendering.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Convert pixel line-height to points
            double lineHeightPixels = 24.0;
            double lineHeightPoints = lineHeightPixels * 72.0 / 96.0;
            Console.WriteLine($"Line height: {lineHeightPoints:F2} points");

            // Create an HTML document with a paragraph
            string htmlContent = "<html><body><p id='text'>Sample text for line-height conversion.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Apply line-height in points to the paragraph
            var paragraph = (Aspose.Html.HTMLElement)document.GetElementById("text");
            paragraph.SetAttribute("style", $"line-height: {lineHeightPoints:F2}pt;");

            // Render the document to PDF
            string outputPath = "output.pdf";
            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine($"PDF saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}