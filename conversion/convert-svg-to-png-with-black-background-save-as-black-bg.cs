// Convert an SVG file to PNG with black background, save as black_bg.png.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.svg";
            string outputPath = "black_bg.png";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""100"" cy=""100"" r=""80"" fill=""red"" />
</svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Configure image save options with black background
            var options = new ImageSaveOptions();
            options.BackgroundColor = Color.Black;
            options.UseAntialiasing = true;

            // Convert SVG to PNG with the specified options
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine($"SVG has been converted to PNG with black background: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}