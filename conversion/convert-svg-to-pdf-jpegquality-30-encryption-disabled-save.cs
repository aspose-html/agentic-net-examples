// Convert an SVG file to PDF with JpegQuality 30 and Encryption disabled, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string sourcePath = "sample.svg";
            string outputPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Configure PDF save options
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            pdfOptions.JpegQuality = 30;
            pdfOptions.Encryption = null; // Ensure encryption is disabled

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, pdfOptions, outputPath);

            Console.WriteLine("SVG has been successfully converted to PDF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}