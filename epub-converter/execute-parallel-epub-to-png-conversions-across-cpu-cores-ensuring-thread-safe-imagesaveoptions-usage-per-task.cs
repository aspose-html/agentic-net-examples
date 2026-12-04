// Execute parallel EPUB to PNG conversions across CPU cores, ensuring thread‑safe ImageSaveOptions usage for each task.

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB files (replace with actual file paths)
            string[] epubFiles = new string[]
            {
                "sample1.epub",
                "sample2.epub",
                "sample3.epub"
            };

            // Output directory for PNG files
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Parallel conversion across available CPU cores
            Parallel.ForEach(epubFiles, epubPath =>
            {
                try
                {
                    if (!File.Exists(epubPath))
                    {
                        Console.WriteLine($"Input file not found: {epubPath}");
                        return;
                    }

                    using (FileStream stream = File.OpenRead(epubPath))
                    {
                        // Create a fresh ImageSaveOptions instance per task (thread‑safe)
                        Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                        options.HorizontalResolution = 300;
                        options.VerticalResolution = 300;

                        // Determine output PNG path (one PNG per EPUB in this example)
                        string outputPath = Path.Combine(
                            outputDir,
                            Path.GetFileNameWithoutExtension(epubPath) + ".png");

                        // Perform the conversion
                        Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

                        Console.WriteLine($"Converted '{epubPath}' to '{outputPath}'.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error converting '{epubPath}': {ex.Message}");
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}