// Render an SVG diagram to PNG with anti‑aliasing enabled and custom DPI for clarity.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PNG paths
            string inputPath = "sample.svg";
            string outputPath = "output.png";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>" +
                                    "<circle cx='100' cy='100' r='80' fill='red' /></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Configure image save options with anti-aliasing and custom DPI
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.UseAntialiasing = true;
            options.HorizontalResolution = 300; // DPI X
            options.VerticalResolution = 300;   // DPI Y

            // Convert SVG to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG has been successfully rendered to PNG with anti-aliasing and custom DPI.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}