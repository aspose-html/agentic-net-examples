// Convert an SVG file to PDF with JpegQuality set to 90 and BackgroundColor set to Gray, then save.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.svg";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.JpegQuality = 90;
            options.BackgroundColor = System.Drawing.Color.Gray;

            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            Console.WriteLine($"SVG converted to PDF successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}