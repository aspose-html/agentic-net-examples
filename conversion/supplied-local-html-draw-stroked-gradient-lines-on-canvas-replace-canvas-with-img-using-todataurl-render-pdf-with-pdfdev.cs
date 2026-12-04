// Using supplied local HTML, draw stroked gradient lines on a canvas, replace canvas with an img using ToDataURL, and render PDF using PdfDevice.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom.Canvas;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create a canvas element
            HTMLCanvasElement canvas = (HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            ICanvasRenderingContext2D context = (ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Create a linear gradient
            ICanvasGradient gradient = context.CreateLinearGradient(0, 0, (double)canvas.Width, 0);
            gradient.AddColorStop(0, "red");
            gradient.AddColorStop(0.4, "green");
            gradient.AddColorStop(0.9, "blue");

            // Apply gradient as fill and stroke style
            context.FillStyle = gradient;
            context.StrokeStyle = gradient;

            // Draw a filled rectangle using the gradient
            context.FillRect(0, 0, (int)canvas.Width, (int)canvas.Height);

            // Replace the canvas with an image using its data URL
            HTMLImageElement img = (HTMLImageElement)document.CreateElement("img");
            img.SetAttribute("src", canvas.ToDataURL());
            canvas.ParentNode.ReplaceChild(img, canvas);

            // Render the document to PDF
            using (PdfDevice device = new PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated successfully at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}