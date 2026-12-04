// Convert HTML with embedded fonts to TIFF after installing matching fonts in Docker to preserve text appearance.

using System;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML that uses a font expected to be installed in the Docker image
            string html = "<!DOCTYPE html><html><head><style>@font-face {font-family: 'CustomFont'; src: local('Arial');} body {font-family: 'CustomFont'; font-size: 24px;}</style></head><body>Hello, world with custom font!</body></html>";

            // Load HTML from the string (base URI is not needed for external resources)
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Set up image save options for TIFF output
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;
            options.BackgroundColor = System.Drawing.Color.White;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Destination file path
            string outputPath = "output.tiff";

            // Convert HTML to TIFF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"TIFF image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}