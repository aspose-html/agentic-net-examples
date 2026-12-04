// Render HTML to JPEG using FitToContentHeight flag and save as fitheight.jpg.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define HTML content
            string htmlContent = "<html><body><h1>Hello World</h1><p>This is a sample HTML to render.</p></body></html>";

            // Load HTML document from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image rendering options for JPEG with FitToContentHeight
            Aspose.Html.Rendering.Image.ImageRenderingOptions options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;

            // Create image device with output file path
            Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, "fitheight.jpg");

            // Render HTML to JPEG
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}