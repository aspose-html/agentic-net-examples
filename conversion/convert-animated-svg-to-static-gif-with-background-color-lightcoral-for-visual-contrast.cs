// Convert an animated SVG to a static GIF while setting background color to LightCoral for visual contrast.

using System;
using System.IO;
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
            // Define input and output paths
            string svgPath = "animated.svg";
            string outputPath = "static.gif";

            // Create a minimal animated SVG if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect x=""10"" y=""10"" width=""180"" height=""180"" fill=""blue"">
    <animate attributeName=""fill"" values=""blue;green;red;blue"" dur=""4s"" repeatCount=""indefinite"" />
  </rect>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(svgPath);

            // Configure image save options for GIF with background color
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            options.BackgroundColor = System.Drawing.Color.LightCoral;

            // Convert SVG to static GIF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            System.Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}