// Render html-nested-image.html from the ZIP archive to outputs/nested.jpg, confirming nested image resolution.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string zipPath = "html-nested-image.zip";
            string extractDir = "temp";
            string htmlPath = Path.Combine(extractDir, "html-nested-image.html");
            string outputPath = Path.Combine("outputs", "nested.jpg");

            // Ensure directories exist
            Directory.CreateDirectory(extractDir);
            Directory.CreateDirectory("outputs");

            // Extract HTML file from ZIP archive
            if (File.Exists(zipPath))
            {
                ZipFile.ExtractToDirectory(zipPath, extractDir, true);
            }
            else
            {
                Console.WriteLine($"ZIP archive not found: {zipPath}");
                return;
            }

            if (!File.Exists(htmlPath))
            {
                Console.WriteLine($"HTML file not found after extraction: {htmlPath}");
                return;
            }

            // Configure image save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to JPEG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"Conversion completed. Image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}