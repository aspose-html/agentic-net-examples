// Convert SVG to GIF using ImageSaveOptions where HorizontalResolution is 96 DPI and VerticalResolution is 96 DPI.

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
            // Define input SVG and output GIF paths
            string inputSvgPath = "sample.svg";
            string outputGifPath = "output.gif";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputSvgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""100"" height=""100"" fill=""red"" />
</svg>";
                File.WriteAllText(inputSvgPath, svgContent);
            }

            // Configure image save options for GIF with 96 DPI resolution
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Convert SVG to GIF
            Aspose.Html.Converters.Converter.ConvertSVG(inputSvgPath, options, outputGifPath);

            Console.WriteLine("SVG has been successfully converted to GIF: " + outputGifPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}