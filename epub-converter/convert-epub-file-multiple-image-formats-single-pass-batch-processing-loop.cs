// Convert an EPUB file to multiple image formats in a single pass using a batch processing loop.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = "Data";
            string outputDir = "Output";
            string epubFileName = "sample.epub";
            string epubPath = Path.Combine(dataDir, epubFileName);

            // Ensure output directory exists
            Directory.CreateDirectory(outputDir);

            // Define target image formats and corresponding file extensions
            var targetFormats = new List<(Aspose.Html.Rendering.Image.ImageFormat format, string extension)>
            {
                (Aspose.Html.Rendering.Image.ImageFormat.Jpeg, "jpg"),
                (Aspose.Html.Rendering.Image.ImageFormat.Png, "png"),
                (Aspose.Html.Rendering.Image.ImageFormat.Bmp, "bmp"),
                (Aspose.Html.Rendering.Image.ImageFormat.Tiff, "tiff")
            };

            // Open the EPUB file once and reuse the stream for each conversion
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                foreach (var fmt in targetFormats)
                {
                    // Configure image save options for the current format
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(fmt.format);

                    // Build output file path
                    string outputPath = Path.Combine(outputDir, $"output.{fmt.extension}");

                    // Perform conversion
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);

                    // Reset stream position for the next iteration
                    epubStream.Position = 0;
                }
            }

            Console.WriteLine("EPUB conversion to multiple image formats completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during EPUB conversion: {ex.Message}");
        }
    }
}