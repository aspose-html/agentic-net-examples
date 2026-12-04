// Batch convert HTML files to JPG, logging each file's resolution and background color settings for audit.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Define input files
            string[] inputs = new string[] { "sample1.html", "sample2.html" };

            // Ensure sample input files exist
            foreach (string path in inputs)
            {
                if (!File.Exists(path))
                {
                    File.WriteAllText(path, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
                }
            }

            // Process each HTML file
            for (int i = 0; i < inputs.Length; i++)
            {
                string inputPath = inputs[i];

                using (var document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    // Configure image save options
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;
                    options.BackgroundColor = System.Drawing.Color.Beige;

                    string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(inputPath) + ".jpg");

                    // Log settings for audit
                    Console.WriteLine($"Converting '{inputPath}' to JPEG:");
                    Console.WriteLine($"  HorizontalResolution = {options.HorizontalResolution}");
                    Console.WriteLine($"  VerticalResolution   = {options.VerticalResolution}");
                    Console.WriteLine($"  BackgroundColor      = {options.BackgroundColor}");

                    // Perform conversion
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                    Console.WriteLine($"  Output saved to '{outputPath}'");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}