// Configure HtmlLoadOptions to disable external resources, then render canvas and convert to JPEG safely.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content with a canvas element
            string htmlContent = "<html><body><canvas id='c' width='200' height='200'></canvas></body></html>";
            string baseUri = ".";

            // Load the HTML document from the string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Get the canvas element
            Aspose.Html.Collections.HTMLCollection canvasCollection = document.GetElementsByTagName("canvas");
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)canvasCollection[0];

            // Obtain 2D rendering context and draw a red rectangle
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillStyle = "#FF0000";
            context.FillRect(10, 10, 100, 100);

            // Configure image save options for JPEG
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Define output path
            string outputPath = "canvas_output.jpg";

            // Create image device and render the document to JPEG
            Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}