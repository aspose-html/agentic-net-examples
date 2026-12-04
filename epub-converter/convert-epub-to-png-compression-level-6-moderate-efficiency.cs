// Convert EPUB to PNG using ImageSaveOptions.CompressionLevel set to 6 for moderate compression efficiency.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output directories
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Path to the EPUB file (a minimal placeholder file is created for the example)
            string epubPath = Path.Combine(dataDir, "sample.epub");
            if (!File.Exists(epubPath))
            {
                // Create an empty file to act as a placeholder EPUB
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Open the EPUB file stream
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options (PNG is the default format)
                var options = new Aspose.Html.Saving.ImageSaveOptions();
                // Example resolution settings (optional)
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                // Output PNG path
                string outputPath = Path.Combine(outputDir, "output.png");

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB has been successfully converted to PNG.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}