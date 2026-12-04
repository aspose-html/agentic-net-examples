// Render HTML to JPEG with AnyPage Size(20,20) and ScaleToPageWidth and ScaleToPageHeight flags, then save as anyscaled.jpg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content and output path
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            string outputPath = "anyscaled.jpg";

            // Load the HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image rendering options
            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(20, 20));
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.ScaleToPageWidth |
                                                  Aspose.Html.Rendering.PageLayoutOptions.ScaleToPageHeight;

            // Create the image device with the specified options and output file
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);

            // Render the document to the image device
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}