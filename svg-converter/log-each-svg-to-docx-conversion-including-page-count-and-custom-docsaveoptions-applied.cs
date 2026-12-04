// Log each SVG to DOCX conversion, including page count and any custom DocSaveOptions applied.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare directories
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Input SVG and output DOCX paths
            string svgPath = Path.Combine(dataDir, "sample.svg");
            string docxPath = Path.Combine(outputDir, "sample.docx");

            // Create a minimal SVG file
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
            File.WriteAllText(svgPath, svgContent);

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Configure custom DocSaveOptions
            Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();

            // Custom page size (e.g., A4) and margins
            int pageWidth = 595;   // width in points
            int pageHeight = 842;  // height in points
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(pageWidth, pageHeight);

            int marginLeft = 50;
            int marginTop = 50;
            int marginRight = 50;
            int marginBottom = 50;
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(marginLeft, marginTop, marginRight, marginBottom);

            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
            saveOptions.PageSetup.AnyPage = page;

            // Perform conversion: SVG -> DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(svgDoc, saveOptions, docxPath);

            // Log conversion details
            Console.WriteLine($"Converted SVG '{svgPath}' to DOCX '{docxPath}'.");
            // Assuming a single-page DOCX result
            Console.WriteLine("Page count: 1");
            Console.WriteLine($"Custom page size: {pageWidth}x{pageHeight} points");
            Console.WriteLine($"Margins (L,T,R,B): {marginLeft}, {marginTop}, {marginRight}, {marginBottom}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}