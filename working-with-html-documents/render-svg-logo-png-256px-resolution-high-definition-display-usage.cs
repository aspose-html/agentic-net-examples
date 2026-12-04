// Render an SVG logo to PNG at 256 px resolution for high‑definition display usage.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PNG paths
            string svgPath = "logo.svg";
            string outputPath = "logo.png";

            // Create a minimal SVG file (a simple circle logo)
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""256"" height=""256"" viewBox=""0 0 256 256"">
  <circle cx=""128"" cy=""128"" r=""100"" fill=""#4A90E2"" />
</svg>";
            File.WriteAllText(svgPath, svgContent);

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 256;
            options.VerticalResolution = 256;
            options.UseAntialiasing = true;
            options.BackgroundColor = System.Drawing.Color.White;

            // Convert SVG to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine($"SVG has been rendered to PNG at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}