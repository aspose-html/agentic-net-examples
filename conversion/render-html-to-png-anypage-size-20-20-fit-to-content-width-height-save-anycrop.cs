// Render HTML to PNG with AnyPage Size(20,20) and both FitToContentWidth and FitToContentHeight flags, then save as anycrop.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = "<html><body><h1>Hello World</h1></body></html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Set up image rendering options
            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth |
                                                  Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(20, 20));

            // Create image device with output path
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, "anycrop.png");

            // Render HTML to PNG
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}