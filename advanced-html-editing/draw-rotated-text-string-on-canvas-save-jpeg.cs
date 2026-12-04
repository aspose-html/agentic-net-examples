// Use ICanvasRenderingContext2D to draw a rotated text string on a canvas and save as JPEG.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "rotated_text.jpg";

            // Create an HTML document with a blank body
            var document = new Aspose.Html.HTMLDocument("<!DOCTYPE html><html><body></body></html>", "about:blank");

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)400;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context and draw rotated text
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillStyle = "white";
            context.FillRect(0, 0, 400, 200);
            context.Save();
            context.Translate(200, 100);
            context.Rotate(Math.PI / 4);
            context.FillStyle = "black";
            context.Font = "20px Arial";
            context.FillText("Rotated Text", 0, 0);
            context.Restore();

            // Save the canvas as a JPEG image
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Image saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}