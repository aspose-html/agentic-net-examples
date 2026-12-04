// Run parallel conversions from EPUB to TIFF using Task.Run for each file, handling exceptions individually.

using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample EPUB files (replace with actual paths as needed)
            string[] epubFiles = new string[]
            {
                "sample1.epub",
                "sample2.epub"
            };

            // Ensure output directory exists
            string outputDir = "output";
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            // Create placeholder EPUB files if they do not exist
            foreach (var path in epubFiles)
            {
                if (!File.Exists(path))
                    File.WriteAllBytes(path, new byte[0]); // empty placeholder
            }

            List<Task> tasks = new List<Task>();

            foreach (string epubPath in epubFiles)
            {
                tasks.Add(Task.Run(() =>
                {
                    try
                    {
                        using (FileStream stream = File.OpenRead(epubPath))
                        {
                            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                            string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(epubPath) + ".tiff");
                            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                            Console.WriteLine($"Converted '{epubPath}' to '{outputPath}'.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error converting '{epubPath}': {ex.Message}");
                    }
                }));
            }

            Task.WaitAll(tasks.ToArray());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}