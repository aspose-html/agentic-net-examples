// Convert an SVG file to DOCX with FontEmbeddingRule set to embed all fonts.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input SVG file
            string inputPath = "sample.svg";
            if (!File.Exists(inputPath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><rect width=""100"" height=""100"" fill=""red""/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Prepare output DOCX file path
            string outputPath = "output.docx";

            // Configure DOCX save options with full font embedding
            DocSaveOptions options = new DocSaveOptions();
            options.FontEmbeddingRule = FontEmbeddingRule.Full;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}