// Convert EPUB to BMP while recording source file path, output location, and options used into a log.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "output.bmp";

            Console.WriteLine($"Source EPUB: {sourcePath}");
            Console.WriteLine($"Output BMP: {outputPath}");

            // Configure image save options for BMP format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            Console.WriteLine($"Image format set to: {Aspose.Html.Rendering.Image.ImageFormat.Bmp}");

            using (Stream stream = File.OpenRead(sourcePath))
            {
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}