// Use file path overload of Converter.ConvertSVG to convert an SVG file to DOCX and save locally.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputSvgPath = "sample.svg";
            string outputDocxPath = "output.docx";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputSvgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange"" />
</svg>";
                File.WriteAllText(inputSvgPath, svgContent);
            }

            // Configure DOCX save options
            Aspose.Html.Saving.DocSaveOptions docOptions = new Aspose.Html.Saving.DocSaveOptions();
            docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Perform the conversion from SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(inputSvgPath, docOptions, outputDocxPath);

            Console.WriteLine($"SVG file '{inputSvgPath}' was successfully converted to DOCX at '{outputDocxPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}