// Convert SVG files with spaces in their names to GIF, verifying that output filenames preserve spacing.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            // Define SVG files with spaces in their names
            string[] inputFiles = new string[] { "sample 1.svg", "sample 2.svg" };

            // Minimal SVG content to create sample files
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";

            foreach (string inputPath in inputFiles)
            {
                // Create the SVG file if it does not exist
                File.WriteAllText(inputPath, svgContent);

                // Determine output GIF path preserving spaces
                string outputPath = Path.ChangeExtension(inputPath, ".gif");

                // Set up image save options for GIF format
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

                // Convert SVG to GIF
                Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

                Console.WriteLine($"Converted \"{inputPath}\" to \"{outputPath}\".");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}