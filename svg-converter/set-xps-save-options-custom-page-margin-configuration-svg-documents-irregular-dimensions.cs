// Set XpsSaveOptions to use a custom page margin configuration for SVG documents with irregular dimensions.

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
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'><rect width='200' height='100' style='fill:blue'/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            SVGDocument document = new SVGDocument(svgPath);
            XpsSaveOptions options = new XpsSaveOptions();

            Size size = new Size(800, 600);
            Margin margin = new Margin(10, 20, 10, 20);
            Page page = new Page(size, margin);
            options.PageSetup.AnyPage = page;

            string outputPath = "output.xps";
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}