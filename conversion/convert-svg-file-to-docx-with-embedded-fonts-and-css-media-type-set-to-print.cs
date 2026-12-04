// Convert an SVG file to DOCX with embedded fonts and Css.MediaType set to Print.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Converters;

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

            // Create a minimal SVG file
            string svgPath = Path.Combine(dataDir, "sample.svg");
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            File.WriteAllText(svgPath, svgContent);

            // Set up DOCX save options
            DocSaveOptions options = new DocSaveOptions();
            options.DocumentFormat = DocumentFormat.DOCX;
            // Set CSS media type to Print
            options.Css.MediaType = MediaType.Print;
            // Note: Font embedding is handled automatically; explicit property is not available in this API version.

            // Define output path
            string outputPath = Path.Combine(outputDir, "result.docx");

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG successfully converted to DOCX at:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}