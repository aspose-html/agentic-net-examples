// Create a document, add a canvas element with drawing commands, and export to PNG image.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create an HTML document with a basic structure
            var document = new Aspose.Html.HTMLDocument(
                "<!DOCTYPE html><html><head><meta charset=\"utf-8\"></head><body></body></html>",
                "about:blank");

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)800;
            canvas.Height = (ulong)600;

            // Get 2D rendering context
            var ctx = canvas.GetContext("2d") as Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D;
            if (ctx != null)
            {
                // Fill background
                ctx.FillStyle = "lightgray";
                ctx.FillRect(0, 0, 800, 600);

                // Draw some text
                ctx.FillStyle = "blue";
                ctx.Font = "30px Arial";
                ctx.FillText("Hello, Aspose!", 50, 100);
            }

            // Append canvas to the document body
            document.Body.AppendChild(canvas);

            // Set up image save options for PNG
            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

            // Output file path
            string outputPath = "canvas_output.png";

            // Convert HTML document (with canvas) to PNG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"Canvas rendered and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}