// Initialize an HTMLDocument with a configured Configuration and render it to PNG using Converter.ConvertHTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello Aspose.HTML</h1></body></html>";
            string htmlPath = "sample.html";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Output PNG path
            string outputPath = "output.png";

            // Create a configuration instance
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Initialize HTMLDocument with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Set image save options for PNG format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTMLDocument to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed. PNG saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}