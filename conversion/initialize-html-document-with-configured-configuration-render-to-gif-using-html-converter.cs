// Initialize an HTMLDocument with a configured Configuration and render it to GIF using Converter.ConvertHTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a configuration instance (default settings)
            var config = Aspose.Html.Configuration.Create();

            // Initialize HTMLDocument with the configuration (load a simple URL)
            var document = new Aspose.Html.HTMLDocument("https://example.com", config);

            // Set up image save options for GIF format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Define output file path
            string outputPath = "output.gif";

            // Convert HTML to GIF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}