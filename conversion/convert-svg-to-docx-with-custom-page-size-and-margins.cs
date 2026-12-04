// Convert an SVG file to DOCX with custom page size and margins, save as custom_page.docx.

using System;
using System.IO;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string inputPath = Path.Combine(baseDir, "sample.svg");
            string outputPath = Path.Combine(baseDir, "custom_page.docx");

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"lightblue\"/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Define custom page size (8.5 x 11 inches = 612 x 792 points) and margins (1 inch = 72 points)
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(612, 792);
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(72, 72, 72, 72);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);

            // Configure DOCX save options with the custom page setup
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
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