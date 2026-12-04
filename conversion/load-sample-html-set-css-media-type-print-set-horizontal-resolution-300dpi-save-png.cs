// Load sample.html, set Css.MediaType to Print and set HorizontalResolution to 300 DPI, then save PNG as css_horiz_300.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(
                    inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>"
                );
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(
                Aspose.Html.Rendering.Image.ImageFormat.Png
            );
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            var device = new Aspose.Html.Rendering.Image.ImageDevice(
                options,
                "css_horiz_300.png"
            );

            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}