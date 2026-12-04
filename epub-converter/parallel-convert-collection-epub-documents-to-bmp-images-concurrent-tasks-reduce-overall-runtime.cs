// Parallel convert a collection of EPUB documents to BMP images with concurrent tasks to reduce overall runtime.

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
            // Sample EPUB file paths (replace with actual files)
            var epubFiles = new List<string>
            {
                "sample1.epub",
                "sample2.epub",
                "sample3.epub"
            };

            // Base output directory
            string baseOutputDir = "output";
            if (!Directory.Exists(baseOutputDir))
                Directory.CreateDirectory(baseOutputDir);

            // Parallel conversion
            Parallel.ForEach(epubFiles, epubPath =>
            {
                try
                {
                    if (!File.Exists(epubPath))
                    {
                        Console.WriteLine($"Input file not found: {epubPath}");
                        return;
                    }

                    string outputDir = Path.Combine(baseOutputDir, Path.GetFileNameWithoutExtension(epubPath));
                    if (!Directory.Exists(outputDir))
                        Directory.CreateDirectory(outputDir);

                    // Create image save options for BMP format
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

                    // Open EPUB file stream
                    using (Stream stream = File.OpenRead(epubPath))
                    {
                        // Convert EPUB to BMP images (each page will be saved in the output directory)
                        Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputDir);
                    }

                    Console.WriteLine($"Converted '{epubPath}' to BMP images in '{outputDir}'.");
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