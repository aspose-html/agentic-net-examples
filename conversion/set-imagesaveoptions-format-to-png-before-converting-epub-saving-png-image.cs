// Set ImageSaveOptions.Format to ImageFormat.Png explicitly before converting EPUB, saving the PNG image file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare directories
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Sample EPUB file path (creates an empty placeholder if missing)
            string epubPath = Path.Combine(dataDir, "sample.epub");
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Open EPUB stream
            using (FileStream stream = File.OpenRead(epubPath))
            {
                // Configure image save options with explicit PNG format
                var options = new Aspose.Html.Saving.ImageSaveOptions();
                options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

                // Output PNG path
                string outputPath = Path.Combine(outputDir, "output.png");

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

                Console.WriteLine($"EPUB has been converted to PNG: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}