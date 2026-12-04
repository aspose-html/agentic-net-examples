// Create a CSS -aspose- rule that adds a background color to all canvas elements in the PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("<!DOCTYPE html><html><head></head><body></body></html>", "about:blank");

            // Create a style element and add CSS rule for canvas background color
            Aspose.Html.HTMLElement style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.InnerHTML = "canvas { background-color: #FFCC00; }";
            document.Body.AppendChild(style);

            // Define output PDF path
            string outputPath = "canvas_background.pdf";

            // Render the document to PDF
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}