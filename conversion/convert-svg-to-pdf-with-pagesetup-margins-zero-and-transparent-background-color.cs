// Convert an SVG file to PDF with PageSetup margins set to zero and BackgroundColor transparent, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            string inputFolder = "Input";
            string inputPath = Path.Combine(inputFolder, "sample.svg");
            // Ensure input folder exists
            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""red"" />
</svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Output PDF file path
            string outputFolder = "Output";
            string outputPath = Path.Combine(outputFolder, "sample.pdf");
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            // Set page size (e.g., 800x600) and zero margins
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(800, 600);
            Aspose.Html.Drawing.Margin zeroMargin = new Aspose.Html.Drawing.Margin(0, 0, 0, 0);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, zeroMargin);
            options.PageSetup.AnyPage = page;
            // Set transparent background
            options.BackgroundColor = System.Drawing.Color.Transparent;

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine($"SVG has been successfully converted to PDF: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}