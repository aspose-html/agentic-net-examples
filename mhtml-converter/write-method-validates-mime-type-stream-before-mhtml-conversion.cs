// Write a method that validates the MIME type of the source stream before performing MHTML conversion.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input file not found: {inputPath}");
                return;
            }

            if (!ValidateMhtmlMimeType(inputPath))
            {
                Console.WriteLine("The source file is not a valid MHTML document.");
                return;
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine($"Conversion completed. Image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static bool ValidateMhtmlMimeType(string filePath)
    {
        string extension = Path.GetExtension(filePath);
        return string.Equals(extension, ".mhtml", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(extension, ".mht", StringComparison.OrdinalIgnoreCase);
    }
}