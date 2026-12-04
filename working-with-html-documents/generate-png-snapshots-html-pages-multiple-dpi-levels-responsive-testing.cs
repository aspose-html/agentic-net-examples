// Generate PNG snapshots of HTML pages at multiple DPI levels for responsive testing.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1><p>This is a test page.</p></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Ensure output directory exists
            string outputDir = "output";
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // DPI levels for snapshots
            int[] dpis = new int[] { 72, 150, 300 };

            foreach (int dpi in dpis)
            {
                // Configure rendering options with specific DPI
                Aspose.Html.Rendering.Image.ImageRenderingOptions options = new Aspose.Html.Rendering.Image.ImageRenderingOptions()
                {
                    HorizontalResolution = dpi,
                    VerticalResolution = dpi
                };

                // Define output file path
                string outputPath = Path.Combine(outputDir, $"snapshot_{dpi}dpi.png");

                // Create image device
                Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);

                // Render the document to PNG
                document.RenderTo(device);
            }

            Console.WriteLine("PNG snapshots created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}