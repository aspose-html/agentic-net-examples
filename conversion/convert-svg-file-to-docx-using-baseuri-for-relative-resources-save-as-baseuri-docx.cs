// Convert an SVG file to DOCX using baseUri for relative resources, save as baseuri_docx.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input SVG file
            string dataDir = "Data";
            System.IO.Directory.CreateDirectory(dataDir);
            string inputPath = System.IO.Path.Combine(dataDir, "sample.svg");
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><rect width=""200"" height=""200"" fill=""lightblue""/></svg>";
                System.IO.File.WriteAllText(inputPath, minimalSvg);
            }

            // Read SVG content
            string svgCode = System.IO.File.ReadAllText(inputPath);

            // Determine base URI for relative resources
            string baseFolder = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(inputPath));
            string baseUri = new Uri(baseFolder + System.IO.Path.DirectorySeparatorChar).AbsoluteUri;

            // Prepare output path
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "baseuri_docx.docx");

            // Set DOCX save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Convert SVG to DOCX using base URI
            Aspose.Html.Converters.Converter.ConvertSVG(svgCode, baseUri, options, outputPath);

            Console.WriteLine("SVG successfully converted to DOCX: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}