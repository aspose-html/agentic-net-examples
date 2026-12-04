// Convert an SVG file to DOCX with A4 size and 1-inch margins, save as a4_margins.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output DOCX paths
            string documentPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.svg");
            string savePath = Path.Combine(Directory.GetCurrentDirectory(), "a4_margins.docx");

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(documentPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                File.WriteAllText(documentPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

            // Set up DOCX save options with A4 size and 1-inch margins
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // A4 size in points (595 x 842)
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(595, 842);

            // 1-inch margins (72 points per inch)
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(72, 72, 72, 72);

            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}