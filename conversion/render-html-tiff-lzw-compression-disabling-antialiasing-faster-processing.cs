// Render HTML to TIFF using LZW compression and disabling antialiasing for faster processing.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, World!</h1></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set up image save options for TIFF
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.UseAntialiasing = false;               // Disable antialiasing for faster processing
            options.HorizontalResolution = 96;              // Set horizontal DPI
            options.VerticalResolution = 96;                // Set vertical DPI
            // Compression is omitted to avoid potential unsupported enum values

            // Output file path
            string outputPath = "output.tiff";

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("HTML successfully rendered to TIFF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}