// Convert an SVG file to DOCX using Converter.ConvertSVG with DocSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare directories
            string dataDir = "Data";
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(dataDir);
            System.IO.Directory.CreateDirectory(outputDir);

            // Create a sample SVG file if it does not exist
            string sourcePath = System.IO.Path.Combine(dataDir, "sample.svg");
            if (!System.IO.File.Exists(sourcePath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue""/>
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange""/>
  <text x=""100"" y=""115"" font-size=""30"" text-anchor=""middle"" fill=""white"">SVG</text>
</svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            // Define output path
            string outputPath = System.IO.Path.Combine(outputDir, "result.docx");

            // Set up DOCX save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("Output file: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}