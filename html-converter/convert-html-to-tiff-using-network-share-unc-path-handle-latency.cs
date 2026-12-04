// Convert HTML to TIFF using a network share UNC path as source and handle potential latency.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define UNC source path and output path
            string sourcePath = @"\\Server\Share\sample.html";
            string outputPath = @"C:\Temp\output.tiff";

            // Ensure the source file exists (create a minimal sample if needed)
            if (!File.Exists(sourcePath))
            {
                // Create directory if it does not exist
                string sourceDir = Path.GetDirectoryName(sourcePath);
                if (!Directory.Exists(sourceDir))
                {
                    Directory.CreateDirectory(sourceDir);
                }

                // Write simple HTML content
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><body><h1>Sample</h1></body></html>");
            }

            // Optional: configure timeout to handle potential latency
            var config = new Aspose.Html.Configuration();
            var runtimeService = config.GetService<Aspose.Html.Services.IRuntimeService>();
            runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(30);

            // Load the HTML document from the UNC path using the configuration
            var document = new Aspose.Html.HTMLDocument(sourcePath, config);

            // Set up image save options for TIFF format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}