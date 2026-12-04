// Convert an SVG file to PNG with 300 DPI resolution and antialiasing enabled, save as highres_aa.png.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            System.String inputPath = "sample.svg";
            // Output PNG file path
            System.String outputPath = "highres_aa.png";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                System.String svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
  <rect width='100' height='100' fill='red' />
</svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.UseAntialiasing = true;

            // Convert SVG to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            System.Console.WriteLine("SVG has been successfully converted to PNG with antialiasing.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}