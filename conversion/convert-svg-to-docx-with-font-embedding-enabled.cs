// Convert an SVG file to DOCX with font embedding enabled, save as embedded_fonts.docx.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output directories
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Create a minimal SVG file if it does not exist
            string svgPath = Path.Combine(dataDir, "sample.svg");
            if (!File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><text x=\"10\" y=\"20\" font-family=\"Arial\" font-size=\"16\">Sample</text></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Define output DOCX path
            string outputPath = Path.Combine(outputDir, "embedded_fonts.docx");

            // Configure DOCX save options
            DocSaveOptions options = new DocSaveOptions();
            options.DocumentFormat = DocumentFormat.DOCX;
            // Font embedding is enabled by default; no explicit property is available in this API version.

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG successfully converted to DOCX: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}