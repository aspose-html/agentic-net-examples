// Set ImageSaveOptions background color to white when converting SVG to JPEG.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output JPEG paths
            string inputPath = "sample.svg";
            string outputPath = "output.jpg";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""red"" />
</svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Configure image save options with white background
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
            options.BackgroundColor = Color.White;

            // Convert SVG to JPEG
            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to JPEG with a white background.");
            Console.WriteLine($"Output file: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}