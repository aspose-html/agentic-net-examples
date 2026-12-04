// Convert 750 pixel height to points and apply the value to set line spacing in PDF text.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Convert 750 pixels to points
            double heightPixels = 750.0;
            double heightPoints = heightPixels * 72.0 / 96.0;
            System.Console.WriteLine($"Height in points: {heightPoints:F2}");

            // Sample HTML content
            string htmlContent = "<html><body><p id='p1'>Sample line 1<br/>Sample line 2</p></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Apply line spacing (line-height) to the paragraph
            var paragraph = (Aspose.Html.HTMLElement)document.GetElementById("p1");
            paragraph.SetAttribute("style", $"line-height:{heightPoints:F2}pt;");

            // Set up PDF rendering options
            var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            // Render to PDF file
            using (var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, "output.pdf"))
            {
                document.RenderTo(pdfDevice);
            }

            System.Console.WriteLine("PDF generated successfully with custom line spacing.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}