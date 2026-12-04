// Batch transform EPUB documents into GIF animations by iterating over source files and calling Converter.ConvertEPUB.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputDirectory = "InputEpubs";
            string outputDirectory = "OutputGifs";

            // Ensure output directory exists
            if (!Directory.Exists(outputDirectory))
                Directory.CreateDirectory(outputDirectory);

            // Get all EPUB files in the input directory
            string[] epubFiles = Directory.GetFiles(inputDirectory, "*.epub", SearchOption.TopDirectoryOnly);

            foreach (string epubPath in epubFiles)
            {
                string outputPath = Path.Combine(outputDirectory,
                    Path.GetFileNameWithoutExtension(epubPath) + ".gif");

                using (FileStream epubStream = File.OpenRead(epubPath))
                {
                    var options = new Aspose.Html.Saving.ImageSaveOptions(
                        Aspose.Html.Rendering.Image.ImageFormat.Gif);

                    // Optional settings
                    options.UseAntialiasing = true;
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;

                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
                }

                Console.WriteLine($"Converted '{epubPath}' to GIF at '{outputPath}'.");
            }

            Console.WriteLine("Batch conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}