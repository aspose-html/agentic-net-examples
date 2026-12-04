// Convert pixel measurements to inches and apply them to set border radii in PDF vector graphics.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Predefined pixel values
            double widthPixels = 200;
            double heightPixels = 100;
            double borderPixels = 5;
            double radiusPixels = 20;

            const double ppi = 96.0;

            // Convert to inches
            double widthInches = widthPixels / ppi;
            double heightInches = heightPixels / ppi;

            // Convert to points (1 inch = 72 points)
            double borderPoints = borderPixels * 72.0 / ppi;
            double radiusPoints = radiusPixels * 72.0 / ppi;

            // Output conversion results
            Console.WriteLine($"Width: {widthPixels} px => {widthInches:F4} in");
            Console.WriteLine($"Height: {heightPixels} px => {heightInches:F4} in");
            Console.WriteLine($"Border: {borderPixels} px => {borderPoints:F2} pt");
            Console.WriteLine($"Radius: {radiusPixels} px => {radiusPoints:F2} pt");

            // Create an HTML document from inline content
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)widthPixels;
            canvas.Height = (ulong)heightPixels;
            canvas.Style.Border = $"{borderPoints:F2}pt solid red";
            canvas.Style.SetProperty("border-radius", $"{radiusPoints:F2}pt");

            // Append canvas to the document body
            document.Body.AppendChild(canvas);

            // Draw a filled rectangle on the canvas
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillStyle = "lightblue";
            context.FillRect(0, 0, (int)widthPixels, (int)heightPixels);

            // Render the document to a PDF file
            string outputPath = "output.pdf";
            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine($"PDF generated at: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}