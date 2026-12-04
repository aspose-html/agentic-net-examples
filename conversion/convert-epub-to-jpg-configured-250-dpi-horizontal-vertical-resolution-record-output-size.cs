// Convert an EPUB to JPG with ImageSaveOptions configured for 250 DPI horizontal and vertical resolution, then record output size.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output paths
            string dataDir = "Data";
            string outputDir = "Output";
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            string epubPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(outputDir, "output.jpg");

            // Ensure a sample EPUB file exists (placeholder)
            if (!File.Exists(epubPath))
            {
                // Create an empty file as a placeholder; replace with a valid EPUB for real conversion
                using (FileStream placeholder = File.Create(epubPath)) { }
            }

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 250;
            options.VerticalResolution = 250;

            // Convert EPUB to JPEG
            using (FileStream stream = File.OpenRead(epubPath))
            {
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            // Record output file size
            FileInfo resultInfo = new FileInfo(outputPath);
            Console.WriteLine($"Conversion completed. Output file size: {resultInfo.Length} bytes.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}