// Render html-canvas.html from the ZIP archive to outputs/canvas.jpg using ImageRenderingOptions with JPEG format.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "html-canvas.html";
            string outputPath = "outputs/canvas.jpg";

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var canvas = (Aspose.Html.HTMLCanvasElement)document.GetElementsByTagName("canvas")[0];
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillStyle = "#FF0000";
            context.FillRect(10, 10, 100, 100);

            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}