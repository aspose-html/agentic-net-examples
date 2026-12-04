// Convert an SVG file to DOCX with page setup and embedded fonts, save as custom_page_font.docx.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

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

            // Create a minimal SVG file
            string svgPath = Path.Combine(dataDir, "sample.svg");
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
            File.WriteAllText(svgPath, svgContent);

            // Set up DOCX save options with page setup
            DocSaveOptions options = new DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Define page size (e.g., 8.5 x 11 inches at 96 DPI => 816 x 1056 pixels)
            Size pageSize = new Size(816, 1056);
            // Uniform margin of 1 inch (96 pixels)
            Margin pageMargin = new Margin(96, 96, 96, 96);
            Page page = new Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to DOCX
            string outputPath = Path.Combine(outputDir, "custom_page_font.docx");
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