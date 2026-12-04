// Batch render a set of MHTML newsletters to PNG images for email preview generation.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output directories
            string inputDir = Path.Combine(Directory.GetCurrentDirectory(), "MhtmlSamples");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "OutputImages");

            // Ensure directories exist
            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            // Create minimal sample MHTML files (for demonstration purposes)
            string[] sampleFiles = new string[]
            {
                Path.Combine(inputDir, "newsletter1.mhtml"),
                Path.Combine(inputDir, "newsletter2.mhtml")
            };

            string sampleContent = @"<html><body><h1>Sample Newsletter</h1><p>This is a test.</p></body></html>";
            foreach (string filePath in sampleFiles)
            {
                // Write simple HTML content; real MHTML would be multipart, but this suffices for the example
                File.WriteAllText(filePath, sampleContent);
            }

            // Process each MHTML file and convert to PNG
            foreach (string mhtmlPath in sampleFiles)
            {
                using (Stream stream = File.OpenRead(mhtmlPath))
                {
                    // Configure image save options for PNG
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                    options.UseAntialiasing = true;
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;

                    // Determine output PNG path
                    string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(mhtmlPath) + ".png");

                    // Convert MHTML to PNG
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);

                    Console.WriteLine("Converted '{0}' to '{1}'", mhtmlPath, outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}