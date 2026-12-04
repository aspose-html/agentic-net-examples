// Load an MHTML email archive, edit its canvas drawing, and export the modified content to JPEG.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Dom.Canvas;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.mhtml";
            string outputPath = "output.jpg";

            // Create a minimal MHTML (HTML) file with a canvas if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><body><canvas id='myCanvas' width='200' height='100'></canvas></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Open the MHTML file as a stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Load the document from the stream
                HTMLDocument document = new HTMLDocument(stream, "about:blank");

                // Get the first canvas element
                HTMLCanvasElement canvas = (HTMLCanvasElement)document.GetElementsByTagName("canvas")[0];

                // Obtain 2D rendering context
                ICanvasRenderingContext2D context = (ICanvasRenderingContext2D)canvas.GetContext("2d");

                // Perform drawing operations
                context.FillStyle = "red";
                context.FillRect(10, 10, 180, 80);

                // Prepare image save options for JPEG
                ImageSaveOptions options = new ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                // Create an image device with the output path
                ImageDevice device = new ImageDevice(options, outputPath);

                // Render the modified document to JPEG
                HtmlRenderer renderer = new HtmlRenderer();
                renderer.Render(device, document);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}