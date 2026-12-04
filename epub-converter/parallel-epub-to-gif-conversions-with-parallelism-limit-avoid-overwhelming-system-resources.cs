// Perform parallel EPUB to GIF conversions with a degree of parallelism limit to avoid overwhelming system resources.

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
            // Sample EPUB files (ensure these exist or are created beforehand)
            List<string> epubFiles = new List<string>
            {
                "sample1.epub",
                "sample2.epub",
                "sample3.epub"
            };

            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            ParallelOptions parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = 4 // Adjust as needed
            };

            Parallel.ForEach(epubFiles, parallelOptions, epubPath =>
            {
                try
                {
                    if (!File.Exists(epubPath))
                    {
                        Console.WriteLine($"Input file not found: {epubPath}");
                        return;
                    }

                    string outputPath = Path.Combine(
                        outputDir,
                        Path.GetFileNameWithoutExtension(epubPath) + ".gif");

                    using (FileStream epubStream = File.OpenRead(epubPath))
                    {
                        var options = new Aspose.Html.Saving.ImageSaveOptions(
                            Aspose.Html.Rendering.Image.ImageFormat.Gif);

                        options.UseAntialiasing = true;
                        options.HorizontalResolution = 300;
                        options.VerticalResolution = 300;

                        Aspose.Html.Converters.Converter.ConvertEPUB(
                            epubStream,
                            options,
                            outputPath);
                    }

                    Console.WriteLine($"Converted '{epubPath}' to '{outputPath}'.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error converting '{epubPath}': {ex.Message}");
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}