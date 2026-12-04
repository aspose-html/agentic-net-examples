// Convert EPUB to GIF while recording overall conversion statistics and outputting them to the console for monitoring.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input EPUB file path (hardcoded for the example)
            string inputPath = "sample.epub";
            // Output directory and GIF file path
            string outputDir = "output";
            string outputPath = Path.Combine(outputDir, "output.gif");

            // Ensure output directory exists
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input file not found: {inputPath}");
                return;
            }

            // Record start time and input file size
            DateTime startTime = DateTime.Now;
            long inputSize = new FileInfo(inputPath).Length;

            // Configure image save options for GIF
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            // Optional: set CSS media type if needed
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;

            // Perform conversion
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            // Record end time and output file size
            DateTime endTime = DateTime.Now;
            long outputSize = new FileInfo(outputPath).Length;
            TimeSpan duration = endTime - startTime;

            // Output conversion statistics
            Console.WriteLine("EPUB to GIF conversion completed.");
            Console.WriteLine($"Input file:  {inputPath}");
            Console.WriteLine($"Output file: {outputPath}");
            Console.WriteLine($"Input size:  {inputSize} bytes");
            Console.WriteLine($"Output size: {outputSize} bytes");
            Console.WriteLine($"Duration:    {duration.TotalSeconds:F2} seconds");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}