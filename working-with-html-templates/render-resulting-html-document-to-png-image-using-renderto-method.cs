// Render the resulting HTML document to a PNG image using the RenderTo method.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content and output path
            string htmlContent = "<html><body><h1>Hello, World!</h1></body></html>";
            string outputPath = "output.png";

            // Load HTML document from inline content
            Aspose.Html.HTMLDocument htmlDocument = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image rendering options
            Aspose.Html.Rendering.Image.ImageRenderingOptions imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();

            // Create image device with the specified output path
            Aspose.Html.Rendering.Image.ImageDevice imgDevice = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, outputPath);

            // Render the HTML document to PNG image
            htmlDocument.RenderTo(imgDevice);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}