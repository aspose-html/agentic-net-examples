// Load sample.html, set BackgroundColor to white, set Css.MediaType to Print, and modify PageSetup, then save PNG as bg_css_pagesetup.png.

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
                File.WriteAllText(inputPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.White;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));

            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, "bg_css_pagesetup.png");
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();

            renderer.Render(device, document);

            Console.WriteLine("Image saved to bg_css_pagesetup.png");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}