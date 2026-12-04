// Create an HTML document, add a meta viewport for responsive design, and test on mobile rendering.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Inline HTML content with a simple body
            string htmlContent = "<!DOCTYPE html><html><head><title>Responsive Test</title></head><body><h1>Hello, mobile!</h1></body></html>";

            // Create HTML document from content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create meta viewport element
            Aspose.Html.HTMLElement meta = (Aspose.Html.HTMLElement)document.CreateElement("meta");
            meta.SetAttribute("name", "viewport");
            meta.SetAttribute("content", "width=device-width, initial-scale=1.0");

            // Append meta to <head>
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(meta);

            // Set up image rendering options (JPEG)
            Aspose.Html.Rendering.Image.ImageRenderingOptions options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = false;
            options.VerticalResolution = Aspose.Html.Drawing.Resolution.FromDotsPerInch(96);
            options.HorizontalResolution = Aspose.Html.Drawing.Resolution.FromDotsPerInch(96);

            // Output path for the rendered image
            string outputPath = "mobile_render.jpg";

            // Create image device and render
            Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
            document.RenderTo(device);

            Console.WriteLine("Rendering completed. Image saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}