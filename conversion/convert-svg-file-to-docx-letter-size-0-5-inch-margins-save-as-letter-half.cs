// Convert an SVG file to DOCX with Letter size and 0.5-inch margins, save as letter_half.docx.

using System;
using System.IO;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            string svgPath = "sample.svg";
            // Output DOCX file path
            string outputPath = "letter_half.docx";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\">" +
                                    "<circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"green\" stroke-width=\"4\" fill=\"yellow\" />" +
                                    "</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(svgPath);

            // Configure DOCX save options with Letter size (8.5"x11") and 0.5" margins
            DocSaveOptions options = new DocSaveOptions();

            // Size in points (1 inch = 72 points)
            Size pageSize = new Size(612, 792); // 8.5 * 72 = 612, 11 * 72 = 792

            // Margin of 0.5 inch = 36 points
            Margin pageMargin = new Margin(36); // uniform margin on all sides

            Page page = new Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG successfully converted to DOCX: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}