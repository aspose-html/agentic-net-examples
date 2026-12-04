// Implement a progress reporter for batch conversion of SVG files to DOCX, showing percentage completed.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputSvgs";
            string outputFolder = "OutputDocs";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Ensure input folder exists; create a sample SVG if none found
            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);

            string[] svgFiles = Directory.GetFiles(inputFolder, "*.svg");
            int total = svgFiles.Length;

            if (total == 0)
            {
                // Create a minimal sample SVG file
                string samplePath = Path.Combine(inputFolder, "sample.svg");
                File.WriteAllText(samplePath,
                    @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
                        <circle cx='50' cy='50' r='40' stroke='green' stroke-width='4' fill='yellow' />
                      </svg>");
                svgFiles = new[] { samplePath };
                total = 1;
            }

            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            for (int i = 0; i < total; i++)
            {
                string svgPath = svgFiles[i];
                string outputPath = Path.Combine(outputFolder,
                    Path.GetFileNameWithoutExtension(svgPath) + ".docx");

                using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath))
                {
                    Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
                }

                int percent = (i + 1) * 100 / total;
                Console.WriteLine($"Converted {i + 1}/{total} ({percent}%) - {Path.GetFileName(outputPath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}