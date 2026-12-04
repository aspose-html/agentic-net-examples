// Load HTML string, set ImageRenderingOptions.UseAntialiasing false, render BMP image, and write file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content
            string htmlContent = "<html><body><h1>Hello, World!</h1></body></html>";
            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            // Configure image save options for BMP format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            // Disable antialiasing
            options.UseAntialiasing = false;
            // Define output file path
            string outputPath = "output.bmp";
            // Convert HTML to BMP image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            Console.WriteLine("Image saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}