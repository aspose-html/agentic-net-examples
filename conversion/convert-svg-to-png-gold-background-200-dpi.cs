// Convert an SVG file to PNG with gold background and 200 DPI resolution.

using System;

class Program
{
    static void Main()
    {
        try
        {
            System.String svgPath = "input.svg";
            System.String pngPath = "output.png";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(svgPath))
            {
                System.IO.File.WriteAllText(svgPath,
                    "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\">" +
                    "<circle cx=\"100\" cy=\"100\" r=\"80\" fill=\"red\"/></svg>");
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;
            options.BackgroundColor = System.Drawing.Color.Gold;
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, pngPath);

            Console.WriteLine("SVG successfully converted to PNG: " + pngPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}