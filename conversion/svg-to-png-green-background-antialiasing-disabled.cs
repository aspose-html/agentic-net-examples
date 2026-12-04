// Convert an SVG file to PNG with green background and antialiasing disabled, save as green_noaa.png.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "sample.svg";
            string outputPath = "green_noaa.png";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><rect width=""200"" height=""200"" fill=""red""/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions();
            options.BackgroundColor = Color.Green;
            options.UseAntialiasing = false;

            // Convert SVG to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            Console.WriteLine($"SVG has been converted to PNG with green background and antialiasing disabled: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}