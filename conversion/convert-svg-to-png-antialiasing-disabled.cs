// Convert an SVG file to PNG with antialiasing disabled and save as no_antialias.png.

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
            string inputPath = "sample.svg";
            string outputPath = "no_antialias.png";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""100"" cy=""100"" r=""80"" fill=""green"" stroke=""black"" stroke-width=""2""/>
</svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Configure image save options with antialiasing disabled
            ImageSaveOptions options = new ImageSaveOptions();
            options.UseAntialiasing = false;

            // Convert SVG to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to PNG without antialiasing.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}