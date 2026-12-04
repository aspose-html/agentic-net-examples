// Convert an EPUB to PNG while assigning ImageSaveOptions.BackgroundColor to white, producing a non-transparent image file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB and output PNG paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            string epubPath = Path.Combine(dataDir, "sample.epub");
            string pngPath = Path.Combine(outputDir, "output.png");

            // Ensure the EPUB file exists (for demo purposes you may place a valid EPUB at the path)
            if (!File.Exists(epubPath))
            {
                Console.WriteLine($"EPUB file not found at '{epubPath}'.");
                return;
            }

            // Open the EPUB file stream
            using (FileStream stream = File.OpenRead(epubPath))
            {
                // Configure image save options with white background
                var options = new Aspose.Html.Saving.ImageSaveOptions();
                options.BackgroundColor = System.Drawing.Color.White;

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, pngPath);
            }

            Console.WriteLine($"Conversion completed. PNG saved to: {pngPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}