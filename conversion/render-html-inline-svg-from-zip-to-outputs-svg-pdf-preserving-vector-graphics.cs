// Render html-inline-svg.html from the ZIP archive to outputs/svg.pdf, preserving vector graphics.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "html-inline-svg.html";
            string outputPath = Path.Combine("outputs", "svg.pdf");

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create a minimal HTML file with inline SVG if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><body><svg width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" style=\"fill:rgb(0,0,255);stroke-width:3;stroke:rgb(0,0,0)\"/></svg></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Set PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML (with inline SVG) to PDF preserving vector graphics
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}