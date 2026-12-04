// Convert an SVG file to PDF with JpegQuality set to 50 and BackgroundColor set to Gray, then save.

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
            // Define input and output file paths
            string inputPath = "sample.svg";
            string outputPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(inputPath);

            // Configure PDF save options
            PdfSaveOptions options = new PdfSaveOptions();
            options.JpegQuality = 50;
            options.BackgroundColor = Color.Gray;

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to PDF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}