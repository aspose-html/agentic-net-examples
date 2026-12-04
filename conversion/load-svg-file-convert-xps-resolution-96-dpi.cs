// Load an SVG file and convert to XPS with resolution set to 96 DPI.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        string sourcePath = "sample.svg";
        string outputPath = "output.xps";

        // Create a minimal SVG file if it does not exist
        if (!File.Exists(sourcePath))
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='green' /></svg>";
            File.WriteAllText(sourcePath, svgContent);
        }

        try
        {
            using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(sourcePath))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;
                options.BackgroundColor = Color.White;

                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 600),
                    new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }

            Console.WriteLine("SVG has been successfully converted to XPS: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}