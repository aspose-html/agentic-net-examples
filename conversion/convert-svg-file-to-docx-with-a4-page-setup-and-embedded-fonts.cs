// Convert an SVG file to DOCX with page setup A4 and embedded fonts.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare directories
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Sample SVG content
            string sourcePath = Path.Combine(dataDir, "sample.svg");
            string svgContent = @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
            File.WriteAllText(sourcePath, svgContent);

            // Output DOCX path
            string outputPath = Path.Combine(outputDir, "result.docx");

            // Configure DOCX save options with A4 page setup
            DocSaveOptions options = new DocSaveOptions();
            options.DocumentFormat = DocumentFormat.DOCX;

            // A4 size in points (approximately 595 x 842)
            Page a4Page = new Page(new Size(595, 842));
            options.PageSetup.AnyPage = a4Page;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Output file: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}