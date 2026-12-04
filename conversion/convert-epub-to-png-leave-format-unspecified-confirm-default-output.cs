// Convert an EPUB to PNG while leaving ImageSaveOptions.Format unspecified, confirming default PNG output.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input EPUB file (placeholder - ensure the file exists or create a minimal one)
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string epubPath = Path.Combine(dataDir, "sample.epub");
            if (!File.Exists(epubPath))
            {
                // Create an empty placeholder file (real EPUB content required for actual conversion)
                using (FileStream fs = File.Create(epubPath))
                {
                    // No content written
                }
            }

            // Open EPUB file stream
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options (default format is PNG)
                ImageSaveOptions options = new ImageSaveOptions();

                // Prepare output path
                string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
                Directory.CreateDirectory(outputDir);
                string outputPath = Path.Combine(outputDir, "output.png");

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}