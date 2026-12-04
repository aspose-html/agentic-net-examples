// Convert an SVG file to DOCX with CSS processing and font embedding, save as css_font.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare directories
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Create a minimal SVG file
            string svgPath = Path.Combine(dataDir, "sample.svg");
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
            File.WriteAllText(svgPath, svgContent);

            // Set up DOCX save options with CSS processing
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen; // enable CSS processing

            // Convert SVG to DOCX
            string outputPath = Path.Combine(outputDir, "css_font.docx");
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}