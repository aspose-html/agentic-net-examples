// Convert an SVG file to DOCX setting DocSaveOptions.DocumentFormat to DOCX, save as explicit_docx.docx.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input SVG file
            string dataDir = "Data";
            Directory.CreateDirectory(dataDir);
            string sourcePath = Path.Combine(dataDir, "sample.svg");
            if (!File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Prepare output path
            string outputDir = "Output";
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "explicit_docx.docx");

            // Set conversion options
            DocSaveOptions options = new DocSaveOptions();
            options.DocumentFormat = DocumentFormat.DOCX;

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("SVG successfully converted to DOCX: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}