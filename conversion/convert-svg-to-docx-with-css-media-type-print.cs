// Convert an SVG file to DOCX with Css.MediaType set to Print, save as css_processed.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input SVG file
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string svgPath = Path.Combine(dataDir, "sample.svg");
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            File.WriteAllText(svgPath, svgContent);

            // Prepare output path
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "css_processed.docx");

            // Configure save options with CSS media type set to Print
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}