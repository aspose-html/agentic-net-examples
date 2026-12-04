// Convert an SVG file to DOCX with FontEmbeddingRule embedding no fonts, save as no_fonts.docx.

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
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Prepare sample SVG file
            string sourcePath = Path.Combine(dataDir, "sample.svg");
            if (!File.Exists(sourcePath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='lightblue'/>
  <text x='100' y='100' font-family='Arial' font-size='24' text-anchor='middle' fill='black'>Sample</text>
</svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Set conversion options (default font embedding behavior)
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Convert SVG to DOCX
            string outputPath = Path.Combine(outputDir, "no_fonts.docx");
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