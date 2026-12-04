// Render HTML to PNG with FitToContentWidth and FitToContentHeight flags and save as crop.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello World</h1><p>This is a test.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth | Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            string outputPath = "crop.png";
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}