// Convert an SVG file to DOCX with page size A3 and margins 0.75 inches.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = Directory.GetCurrentDirectory();
            string svgPath = Path.Combine(dataDir, "sample.svg");
            string outputPath = Path.Combine(dataDir, "output.docx");

            if (!File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"blue\"/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(842, 1191); // A3 size in points
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(54, 54, 54, 54); // 0.75 inches = 54 points
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}