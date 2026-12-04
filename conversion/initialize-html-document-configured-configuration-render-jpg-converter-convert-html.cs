// Initialize an HTMLDocument with a configured Configuration and render it to JPG using Converter.ConvertHTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a configuration (default settings)
            var config = new Aspose.Html.Configuration();

            // HTML content to be converted
            string html = "<h1>Convert HTML to JPG File Format!</h1>";
            string baseUri = "about:blank";

            // Initialize HTMLDocument with content, base URI and configuration
            var document = new Aspose.Html.HTMLDocument(html, baseUri, config);

            // Set up image save options for JPEG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Output file path
            string outputPath = "output.jpg";

            // Convert HTML to JPEG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}