// Convert EPUB to JPEG asynchronously using async methods to avoid blocking the calling thread during processing.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Define input and output locations
            string dataDir = "Data";
            string outputDir = "Output";
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            string epubPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(outputDir, "output.jpg");

            // Ensure the EPUB file exists
            if (!File.Exists(epubPath))
            {
                Console.WriteLine($"EPUB file not found at '{epubPath}'. Please provide a valid file.");
                return;
            }

            // Open the EPUB file stream
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options for JPEG
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                // Perform conversion asynchronously to avoid blocking the calling thread
                await Task.Run(() =>
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath)
                );
            }

            Console.WriteLine($"EPUB successfully converted to JPEG at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}