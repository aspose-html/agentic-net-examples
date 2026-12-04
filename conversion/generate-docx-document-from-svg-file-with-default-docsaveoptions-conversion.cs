// Generate a DOCX document from an SVG file with default DocSaveOptions for conversion.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input SVG and output DOCX paths
            string inputPath = "sample.svg";
            string outputPath = "output.docx";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange"" />
</svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Initialize default DocSaveOptions
            DocSaveOptions options = new DocSaveOptions();

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Input SVG: {Path.GetFullPath(inputPath)}");
            Console.WriteLine($"Output DOCX: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}