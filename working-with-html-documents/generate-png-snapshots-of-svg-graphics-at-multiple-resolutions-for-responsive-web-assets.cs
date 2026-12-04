// Generate PNG snapshots of SVG graphics at multiple resolutions for responsive web assets.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define sample SVG content
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue""/>
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange"" stroke=""black"" stroke-width=""2""/>
  <text x=""100"" y=""115"" font-size=""30"" text-anchor=""middle"" fill=""black"">SVG</text>
</svg>";

            // Paths
            string svgPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.svg");
            File.WriteAllText(svgPath, svgContent);

            // Resolutions (DPI) to generate
            List<int> resolutions = new List<int> { 72, 150, 300 };

            foreach (int dpi in resolutions)
            {
                // Load SVG document
                SVGDocument document = new SVGDocument(svgPath);

                // Configure image save options
                ImageSaveOptions options = new ImageSaveOptions();
                options.HorizontalResolution = dpi;
                options.VerticalResolution = dpi;
                options.BackgroundColor = System.Drawing.Color.White;
                options.UseAntialiasing = true;

                // Output PNG path
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), $"output_{dpi}dpi.png");

                // Convert SVG to PNG
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

                Console.WriteLine($"Generated PNG at {dpi} DPI: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}