// Render HTML to PNG with AnyPage custom size and ScaleToPageWidth and ScaleToPageHeight flags, then save as any_scaled.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Rendering.Image.ImageRenderingOptions options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));
                options.PageSetup.AdjustToWidestPage = true;
                options.BackgroundColor = System.Drawing.Color.Bisque;
                Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, "any_scaled.png");
                document.RenderTo(device);
            }
            Console.WriteLine("HTML rendered to PNG successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}