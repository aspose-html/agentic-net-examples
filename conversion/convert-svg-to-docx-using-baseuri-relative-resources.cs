// Convert an SVG file to DOCX using baseUri for relative resources.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            string inputPath = Path.Combine(dataDir, "sample.svg");
            string outputPath = Path.Combine(outputDir, "result.docx");

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><rect width=""200"" height=""200"" fill=""lightblue""/></svg>";
                File.WriteAllText(inputPath, minimalSvg);
            }

            // Read SVG content
            string svgCode = File.ReadAllText(inputPath);

            // Base URI for resolving relative resources (directory of the SVG file)
            string baseUri = new Uri(dataDir).AbsoluteUri;

            // Set DOCX save options
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Convert SVG to DOCX using base URI
            Aspose.Html.Converters.Converter.ConvertSVG(svgCode, baseUri, options, outputPath);

            Console.WriteLine($"SVG has been successfully converted to DOCX at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}