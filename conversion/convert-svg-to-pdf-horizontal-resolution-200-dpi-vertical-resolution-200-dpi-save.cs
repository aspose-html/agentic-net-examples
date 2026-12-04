// Convert an SVG file to PDF with HorizontalResolution 200 DPI and VerticalResolution 200 DPI, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string svgPath = "sample.svg";
            string pdfPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string minimalSvg = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange"" />
</svg>";
                File.WriteAllText(svgPath, minimalSvg);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Configure PDF save options with desired resolution
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, pdfPath);

            Console.WriteLine($"SVG has been successfully converted to PDF at '{pdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}