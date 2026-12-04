// Convert an SVG file to PDF with JpegQuality set to 10 and BackgroundColor Black, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.svg";
            string outputPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><circle cx=""100"" cy=""100"" r=""80"" fill=""red"" /></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.JpegQuality = 10;
            options.BackgroundColor = System.Drawing.Color.Black;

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