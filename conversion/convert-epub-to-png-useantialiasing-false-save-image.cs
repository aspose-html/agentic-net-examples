// Convert an EPUB to PNG with ImageSaveOptions.UseAntialiasing set to false and save the generated image.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = "Data";
            string outputDir = "Output";
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            string epubPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(outputDir, "output.png");

            if (!File.Exists(epubPath))
            {
                Console.WriteLine($"EPUB file not found at '{epubPath}'. Please place a valid EPUB file there.");
                return;
            }

            using (FileStream stream = File.OpenRead(epubPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions();
                options.UseAntialiasing = false;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine($"EPUB converted to PNG successfully. Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}