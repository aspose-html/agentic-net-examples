// Load a XHTML page, modify its canvas text content, and save the result as a PDF file.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.xhtml";
            string outputPath = "result.pdf";

            // Create a minimal XHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string xhtmlContent = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                                      "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\">\n" +
                                      "<html xmlns=\"http://www.w3.org/1999/xhtml\">\n" +
                                      "<head><title>Sample</title></head>\n" +
                                      "<body></body>\n" +
                                      "</html>";
                File.WriteAllText(inputPath, xhtmlContent);
            }

            // Load the XHTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Create a linear gradient
            var gradient = context.CreateLinearGradient(0, 0, (double)canvas.Width, 0);
            gradient.AddColorStop(0, "red");
            gradient.AddColorStop(0.5, "green");
            gradient.AddColorStop(1, "blue");
            context.FillStyle = gradient;
            context.StrokeStyle = gradient;

            // Draw text on the canvas
            context.FillText("Hello Aspose HTML Canvas!", 10, 90, 500);
            // Draw a rectangle background
            context.FillRect(0, 95, 500, 100);

            // Render the document (including the canvas) to PDF
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}