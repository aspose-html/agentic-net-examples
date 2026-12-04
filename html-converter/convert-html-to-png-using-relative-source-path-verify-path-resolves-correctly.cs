// Convert HTML to PNG using a relative source path and verify that the relative path resolves correctly.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input directories and files
            string inputDir = "input";
            string imagesDir = Path.Combine(inputDir, "images");
            Directory.CreateDirectory(imagesDir);

            // Create a simple PNG image
            string imagePath = Path.Combine(imagesDir, "pic.png");
            using (var bitmap = new Bitmap(100, 100))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.Blue);
                }
                bitmap.Save(imagePath, ImageFormat.Png);
            }

            // Write HTML that references the image with a relative path
            string htmlPath = Path.Combine(inputDir, "sample.html");
            string htmlContent = "<html><body><h1>Test</h1><img src=\"images/pic.png\" alt=\"Sample\"/></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document (relative resources resolve based on the file location)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set PNG image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Prepare output path
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "sample.png");

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"Conversion succeeded. PNG saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}