// Convert an SVG file to DOCX with Css.MediaType set to Print and custom page margins 0.5 inches.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare input SVG file
            string dataDir = "Data";
            Directory.CreateDirectory(dataDir);
            string svgPath = Path.Combine(dataDir, "sample.svg");
            if (!File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Prepare output DOCX path
            string outputPath = Path.Combine(dataDir, "output.docx");

            // Configure save options
            var options = new Aspose.Html.Saving.DocSaveOptions();

            // Set CSS media type to Print
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Define page size (8.5" x 11") and margins (0.5")
            int width = (int)(8.5 * 96);   // 96 DPI conversion
            int height = (int)(11 * 96);
            var size = new Aspose.Html.Drawing.Size(width, height);
            var marginLength = Aspose.Html.Drawing.Unit.FromInches(0.5);
            var margin = new Aspose.Html.Drawing.Margin(marginLength);
            var page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"SVG: {svgPath}");
            Console.WriteLine($"DOCX: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}