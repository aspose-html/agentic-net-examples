// Before converting SVG to PNG, set ImageSaveOptions background to black and enable antialiasing.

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
            // Define input SVG and output PNG paths
            string svgPath = "sample.svg";
            string pngPath = "output.png";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <circle cx='100' cy='100' r='80' fill='red' />
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(svgPath);

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions();
            options.BackgroundColor = System.Drawing.Color.Black;
            options.UseAntialiasing = true;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Convert SVG to PNG with the specified options
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, pngPath);

            Console.WriteLine($"SVG has been successfully converted to PNG at '{pngPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}