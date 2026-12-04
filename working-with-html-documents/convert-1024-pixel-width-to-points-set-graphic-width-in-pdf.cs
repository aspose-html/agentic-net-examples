// Convert 1024 pixel width to points and use the result to set graphic width in PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define inline HTML content
            string htmlContent = "<!DOCTYPE html><html><head><meta charset='utf-8'></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Convert 1024 pixels to points (72 points per inch, 96 pixels per inch)
            double borderPixels = 1024.0;
            double borderPoints = borderPixels * 72.0 / 96.0;

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)borderPixels;          // width in pixels
            canvas.Height = 200;                         // arbitrary height in pixels
            canvas.Style.Width = $"{borderPoints:F2}pt"; // set CSS width in points

            // Draw a filled rectangle covering the canvas width
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillRect(0, 0, (int)borderPixels, 100);

            // Append canvas to the document body
            document.Body.AppendChild(canvas);

            // Render the document to PDF
            string outputPath = "output.pdf";
            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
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