// Convert an SVG file to PNG with green background and antialiasing disabled.

using System;
using System.IO;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.svg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""100"" cy=""100"" r=""80"" fill=""red"" />
</svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            using (SVGDocument document = new SVGDocument(inputPath))
            {
                ImageSaveOptions options = new ImageSaveOptions();
                options.BackgroundColor = System.Drawing.Color.Green;
                options.UseAntialiasing = false;
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }

            Console.WriteLine($"SVG converted to PNG successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}