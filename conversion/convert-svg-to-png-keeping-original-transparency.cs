// Convert an SVG file to PNG while keeping original transparency, save as keep_transparency.png.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "input.svg";
            string outputPath = "keep_transparency.png";

            // Create a minimal SVG file with transparent background if it does not exist
            if (!File.Exists(sourcePath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><rect width=""100"" height=""100"" fill=""none"" stroke=""red""/></svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Configure image save options to preserve transparency
            ImageSaveOptions options = new ImageSaveOptions();
            options.BackgroundColor = System.Drawing.Color.Transparent;
            options.UseAntialiasing = true;

            // Convert SVG to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine($"SVG has been successfully converted to PNG with transparency preserved: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}