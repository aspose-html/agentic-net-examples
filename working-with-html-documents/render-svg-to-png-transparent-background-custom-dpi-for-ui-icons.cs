// Render an SVG file to PNG with transparent background and custom DPI for UI icons.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PNG paths
            string svgPath = "sample.svg";
            string outputPath = "icon.png";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><rect width=""100"" height=""100"" fill=""red""/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load the SVG document
            using (SVGDocument document = new SVGDocument(svgPath))
            {
                // Configure image save options
                ImageSaveOptions options = new ImageSaveOptions();
                options.HorizontalResolution = 300; // Custom DPI
                options.VerticalResolution = 300;   // Custom DPI
                options.BackgroundColor = Color.Transparent; // Transparent background
                options.UseAntialiasing = true;

                // Convert SVG to PNG
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }

            Console.WriteLine($"SVG has been successfully rendered to PNG: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}