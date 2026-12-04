// Use ImageDevice with a fixed 1024 by 768 pixel canvas to render HTML to PNG.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var renderingOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            renderingOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(1024, 768));

            var device = new Aspose.Html.Rendering.Image.ImageDevice(renderingOptions, "output.png");
            document.RenderTo(device);

            Console.WriteLine("HTML has been rendered to PNG successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}