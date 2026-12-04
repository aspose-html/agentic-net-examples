// Log each successful SVG to BMP conversion with source and destination file paths for audit purposes.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputSvgPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.svg");
            string outputBmpPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.bmp");

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputSvgPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                File.WriteAllText(inputSvgPath, svgContent);
            }

            // Set up image save options for BMP format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertSVG(inputSvgPath, options, outputBmpPath);

            // Log successful conversion
            Console.WriteLine($"Converted SVG: '{inputSvgPath}' -> BMP: '{outputBmpPath}'");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during SVG to BMP conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}