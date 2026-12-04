// Apply a custom DPI of 150 when saving an HTML page as a PNG image for sharper output.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var renderingOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions()
            {
                HorizontalResolution = 150,
                VerticalResolution = 150
            };

            var imageDevice = new Aspose.Html.Rendering.Image.ImageDevice(renderingOptions, "output.png");
            document.RenderTo(imageDevice);

            System.Console.WriteLine("HTML page saved as PNG with 150 DPI.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}