// Implement a feature that allows users to specify image DPI in ImageSaveOptions for PNG output.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = "<html><body><h1>Hello, Aspose!</h1></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Configure image save options with DPI settings
            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;
            options.HorizontalResolution = 300; // DPI horizontal
            options.VerticalResolution = 300;   // DPI vertical

            // Output PNG file path
            string outputPath = "output.png";

            // Convert HTML to PNG with specified DPI
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"Image saved to '{outputPath}' with 300 DPI.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}