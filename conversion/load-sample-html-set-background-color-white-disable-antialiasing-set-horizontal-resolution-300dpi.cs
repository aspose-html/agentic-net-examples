// Load sample.html, set BackgroundColor to white, disable UseAntialiasing, and set HorizontalResolution to 300 DPI, then save PNG as bg_white_noaa_300dpi.png.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.White;
            options.UseAntialiasing = false;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, "bg_white_noaa_300dpi.png");

            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}