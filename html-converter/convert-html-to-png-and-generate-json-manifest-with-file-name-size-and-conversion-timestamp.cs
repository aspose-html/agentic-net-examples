// Convert HTML to PNG and generate a JSON manifest containing file name, size, and conversion timestamp.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string htmlPath = "sample.html";
            string pngPath = "output.png";
            string manifestPath = "manifest.json";

            // Create sample HTML content
            string htmlContent = "<!DOCTYPE html><html><body><h1>Hello, Aspose!</h1></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set image save options for PNG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pngPath);

            // Gather file information
            var fileInfo = new System.IO.FileInfo(pngPath);
            var manifest = new
            {
                FileName = fileInfo.Name,
                Size = fileInfo.Length,
                Timestamp = System.DateTime.UtcNow
            };

            // Serialize manifest to JSON
            string json = System.Text.Json.JsonSerializer.Serialize(
                manifest,
                new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

            // Write JSON manifest to file
            System.IO.File.WriteAllText(manifestPath, json);

            System.Console.WriteLine("Conversion completed successfully.");
            System.Console.WriteLine($"PNG saved to: {pngPath}");
            System.Console.WriteLine($"Manifest saved to: {manifestPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}