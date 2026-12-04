// Convert an HTML document containing a canvas element to JPEG using ImageSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "output.jpg";

            // Create a minimal HTML file with a canvas element
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Canvas Test</title></head>
<body>
<canvas id='myCanvas' width='200' height='200'></canvas>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get the canvas element and its 2D rendering context
            var canvasCollection = document.GetElementsByTagName("canvas");
            if (canvasCollection.Length == 0)
                throw new Exception("Canvas element not found in the HTML document.");

            var canvas = (Aspose.Html.HTMLCanvasElement)canvasCollection[0];
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Draw something on the canvas
            context.FillStyle = "#FF0000";
            context.FillRect(10, 10, 100, 100);

            // Configure image save options for JPEG
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Convert the HTML (including the canvas) to JPEG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"Conversion completed. JPEG saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}