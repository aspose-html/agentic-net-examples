// Render HTML document produced from JSON data to PNG and save image with timestamped filename.

using System;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Define JSON data source
            string json = "{\"title\":\"Hello\",\"message\":\"World\"}";
            using JsonDocument jsonDoc = JsonDocument.Parse(json);
            string title = jsonDoc.RootElement.GetProperty("title").GetString();
            string message = jsonDoc.RootElement.GetProperty("message").GetString();

            // Generate HTML content from JSON data
            string htmlContent = $"<html><head><meta charset='UTF-8'></head><body><h1>{title}</h1><p>{message}</p></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image save options for PNG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Create timestamped output file name
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string outputPath = $"output_{timestamp}.png";

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"Image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}