// Convert an SVG file to PNG with 300 DPI resolution and antialiasing enabled.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "input.svg";
            string pngPath = "output.png";

            if (!File.Exists(svgPath))
            {
                File.WriteAllText(svgPath, "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='blue'/></svg>");
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.UseAntialiasing = true;
            options.BackgroundColor = Color.White;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, pngPath);

            Console.WriteLine("SVG has been successfully converted to PNG.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}