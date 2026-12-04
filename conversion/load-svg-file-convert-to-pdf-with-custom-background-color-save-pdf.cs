// Load SVG from a file, convert to PDF with custom BackgroundColor, and save the PDF.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string svgPath = "sample.svg";
            string pdfPath = "result.pdf";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string minimalSvg = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""red"" />
</svg>";
                File.WriteAllText(svgPath, minimalSvg);
            }

            // Configure PDF save options with a custom background color
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.BackgroundColor = System.Drawing.Color.LightGray;

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pdfPath);

            Console.WriteLine($"SVG file '{svgPath}' has been successfully converted to PDF '{pdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}