// Create a scheduled task that periodically converts newly added EPUB files in a directory to GIFs.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = "InputEpubs";
            string outputDir = "OutputGifs";

            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            string[] epubFiles = Directory.GetFiles(inputDir, "*.epub");
            foreach (string epubPath in epubFiles)
            {
                try
                {
                    using (FileStream stream = File.OpenRead(epubPath))
                    {
                        string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(epubPath) + ".gif");
                        var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                        Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                        Console.WriteLine($"Converted '{epubPath}' to '{outputPath}'.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error converting '{epubPath}': {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}