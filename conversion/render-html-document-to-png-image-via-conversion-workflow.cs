// Render an HTMLDocument to a PNG image via the conversion workflow.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            string outputPath = "output.png";

            var htmlDocument = new Aspose.Html.HTMLDocument(html, "about:blank");
            var imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            var imgDevice = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, outputPath);

            htmlDocument.RenderTo(imgDevice);

            Console.WriteLine("Image saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}