// Increase ImageSaveOptions.HorizontalResolution to 300 DPI and convert an SVG file to a GIF image.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input SVG and output GIF paths
            string inputPath = "sample.svg";
            string outputPath = "output.gif";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><rect width=""100"" height=""100"" fill=""red""/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Configure image save options for GIF with 300 DPI horizontal resolution
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300; // optional, keep aspect ratio

            // Convert SVG to GIF
            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            Console.WriteLine($"SVG file '{inputPath}' was successfully converted to GIF '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}