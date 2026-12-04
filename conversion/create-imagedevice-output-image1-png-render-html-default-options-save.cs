// Create ImageDevice with output path "image1.png" and render HTML using default options, then save as image1.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            var device = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, "image1.png");
            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}