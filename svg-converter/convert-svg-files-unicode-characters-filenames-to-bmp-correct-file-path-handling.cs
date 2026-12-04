// Convert SVG files with Unicode characters in filenames to BMP, ensuring correct handling of file paths.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define SVG file with Unicode characters in its name
            string sourcePath = "sample_测试.svg";
            string outputPath = "sample_测试.bmp";

            // Create a minimal SVG file if it does not exist
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, svgContent);
            }

            // Set image save options to BMP format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);

            // Convert SVG to BMP, providing the base path (current directory) and output file path
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, ".", options, outputPath);

            Console.WriteLine("SVG conversion completed successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}