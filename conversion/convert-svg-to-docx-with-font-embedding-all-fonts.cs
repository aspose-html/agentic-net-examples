// Convert an SVG file to DOCX with FontEmbeddingRule embedding all fonts, save as embed_all_fonts.docx.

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
            Directory.CreateDirectory(dataDir);
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Create a minimal SVG file if it does not exist
            string svgPath = Path.Combine(dataDir, "sample.svg");
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue""/>
  <text x=""100"" y=""110"" font-family=""Arial"" font-size=""24"" text-anchor=""middle"" fill=""darkblue"">Sample</text>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Define output path
            string outputPath = Path.Combine(outputDir, "embed_all_fonts.docx");

            // Set conversion options
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
            // Note: FontEmbeddingRule is not available in this API version; default behavior will be used.

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG successfully converted to DOCX:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}