// Using supplied local HTML, set ImageSaveOptions.BackgroundColor to System.Drawing.Color.Blue before converting an SVGDocument to a BMP file.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            string sourcePath = "sample.svg";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""red"" />
</svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Output BMP file path
            string outputPath = "output.bmp";

            // Load the SVG document
            SVGDocument document = new SVGDocument(sourcePath);

            // Configure image save options with blue background
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            options.BackgroundColor = System.Drawing.Color.Blue;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG has been converted to BMP successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}