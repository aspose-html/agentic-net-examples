// Convert an SVG document to DOCX by providing a new DocSaveOptions instance.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare directories and file paths
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string svgPath = Path.Combine(outputDir, "sample.svg");
            string docxPath = Path.Combine(outputDir, "output.docx");

            // Create a minimal SVG file
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
            File.WriteAllText(svgPath, svgContent);

            // Configure DOCX save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, docxPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("SVG file: " + svgPath);
            Console.WriteLine("DOCX file: " + docxPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}