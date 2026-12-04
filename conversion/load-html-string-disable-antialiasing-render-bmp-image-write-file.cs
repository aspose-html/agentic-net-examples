// Load HTML string, configure ImageRenderingOptions.UseAntialiasing false, render BMP image, and write file.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, World!</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var renderingOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            renderingOptions.UseAntialiasing = false;
            string outputPath = "output.bmp";
            var device = new Aspose.Html.Rendering.Image.ImageDevice(renderingOptions, outputPath);
            document.RenderTo(device);
            System.Console.WriteLine("Image saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}