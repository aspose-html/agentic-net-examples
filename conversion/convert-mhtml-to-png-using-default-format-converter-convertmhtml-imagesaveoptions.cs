// Convert an MHTML file to PNG images using the documented default format using Converter.ConvertMHTML with ImageSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML file path (replace with your actual file)
            string inputPath = "sample.mhtml";
            // Output PNG file path (or folder path if multiple pages are generated)
            string outputPath = "output.png";

            // Ensure the input file exists (for demonstration purposes you may need to provide a valid MHTML file)
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input file not found: {inputPath}");
                return;
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine($"Conversion completed. PNG saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}