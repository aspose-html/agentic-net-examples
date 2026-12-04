// Create a PNG image from HTML while setting custom page dimensions via ImageSaveOptions.

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content
            string htmlContent = "<html><body><h1>Hello, Aspose!</h1></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image rendering options with custom page size
            var renderOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            renderOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromPixels(800),
                    Aspose.Html.Drawing.Length.FromPixels(600)
                )
            );
            renderOptions.HorizontalResolution = 96;
            renderOptions.VerticalResolution = 96;

            // Create image device targeting a PNG file
            var device = new Aspose.Html.Rendering.Image.ImageDevice(renderOptions, "output.png");

            // Render HTML to PNG
            document.RenderTo(device);

            System.Console.WriteLine("PNG image created successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}