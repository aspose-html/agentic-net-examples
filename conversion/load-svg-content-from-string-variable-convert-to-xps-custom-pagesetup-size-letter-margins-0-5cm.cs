// Load SVG content from a string variable and convert to XPS with a custom PageSetup size Letter and margins set to 0.5 cm.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // SVG content as a string
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='lightblue'/><circle cx='100' cy='100' r='80' fill='orange'/></svg>";

            // Write SVG content to a temporary file
            string inputPath = Path.Combine(Path.GetTempPath(), "sample.svg");
            File.WriteAllText(inputPath, svgContent);

            // Output XPS file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.xps");

            // Load SVG document from file
            using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath))
            {
                // Configure XPS save options
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Define Letter page size (8.5in x 11in) in points (1in = 72pt)
                Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(612, 792);

                // Define margins of 0.5 cm on all sides
                Aspose.Html.Drawing.Margin margins = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Unit.FromCentimeters(0.5));

                // Create page setup
                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margins);
                options.PageSetup.AnyPage = page;

                // Convert SVG to XPS
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }

            Console.WriteLine("SVG has been successfully converted to XPS at:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}