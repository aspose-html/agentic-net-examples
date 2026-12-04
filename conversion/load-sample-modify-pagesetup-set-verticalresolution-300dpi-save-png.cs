// Load sample.html, modify PageSetup and set VerticalResolution to 300 DPI, then save PNG as pagesetup_vert_300.png.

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
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.VerticalResolution = 300;
            // Modify PageSetup (example: set AnyPage to a default page)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page();

            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, "pagesetup_vert_300.png");
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}