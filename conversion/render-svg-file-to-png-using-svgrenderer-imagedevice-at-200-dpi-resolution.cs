// Render an SVG file to PNG using SvgRenderer with ImageDevice at 200 DPI resolution.

using System;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            string documentPath = "sample.svg";
            // Output PNG file path
            string outputPath = "output.png";

            // Load SVG document
            SVGDocument document = new SVGDocument(documentPath);

            // Configure image save options with 200 DPI resolution
            ImageSaveOptions options = new ImageSaveOptions();
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            // Convert SVG to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG has been successfully rendered to PNG at 200 DPI.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}