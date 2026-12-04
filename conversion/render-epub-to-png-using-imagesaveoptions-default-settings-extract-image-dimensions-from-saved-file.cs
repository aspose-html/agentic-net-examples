// Render EPUB to PNG using ImageSaveOptions with default settings, then extract image dimensions from saved file.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string epubPath = Path.Combine(dataDir, "sample.epub");
            string pngPath = Path.Combine(dataDir, "output.png");

            // Ensure a sample EPUB file exists (placeholder - replace with a real EPUB for actual use)
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[0]); // empty placeholder
            }

            // Convert EPUB to PNG using default ImageSaveOptions
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                ImageSaveOptions options = new ImageSaveOptions();
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, pngPath);
            }

            // Load the generated PNG and extract its dimensions
            using (Image image = Image.FromFile(pngPath))
            {
                Console.WriteLine($"Image saved to: {pngPath}");
                Console.WriteLine($"Width: {image.Width} px");
                Console.WriteLine($"Height: {image.Height} px");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}