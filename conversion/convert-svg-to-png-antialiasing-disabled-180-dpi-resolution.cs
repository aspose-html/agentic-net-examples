// Convert an SVG file to PNG with antialiasing disabled and 180 DPI resolution.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "input.svg";
            string pngPath = "output.png";

            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 180;
            options.VerticalResolution = 180;
            options.UseAntialiasing = false;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, pngPath);
            Console.WriteLine("SVG has been converted to PNG successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}