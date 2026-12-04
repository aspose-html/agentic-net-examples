// Load sample.html, set BackgroundColor to light blue and modify PageSetup, then save PNG as bg_blue_pagesetup.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "bg_blue_pagesetup.png";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleContent);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.LightBlue;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));

            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);

            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}