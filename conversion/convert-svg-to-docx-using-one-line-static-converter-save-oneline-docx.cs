// Convert an SVG file to DOCX using one-line static Converter call, save as oneline_docx.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal SVG file
            string svgPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.svg");
            if (!File.Exists(svgPath))
            {
                File.WriteAllText(svgPath, "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
            }

            // Define output DOCX path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "oneline_docx.docx");

            // Set DOCX save options
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // One-line conversion call
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG successfully converted to DOCX.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}