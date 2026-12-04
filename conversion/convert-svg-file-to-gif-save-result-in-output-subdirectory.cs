// Convert SVG file to GIF and save the result in a subdirectory named output for organization.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            string inputPath = "sample.svg";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Ensure output directory exists
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            // Output GIF file path
            string outputPath = Path.Combine(outputDir, "result.gif");

            // Set image save options for GIF format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Convert SVG to GIF
            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            Console.WriteLine($"SVG has been converted to GIF and saved at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}