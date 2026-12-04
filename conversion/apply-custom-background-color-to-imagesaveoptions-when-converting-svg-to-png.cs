// Apply a custom background color to ImageSaveOptions when converting SVG to PNG.

using System;

class Program
{
    static void Main()
    {
        try
        {
            System.String svgPath = "sample.svg";
            System.String outputPath = "output.png";

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.BackgroundColor = System.Drawing.Color.AliceBlue;
            options.UseAntialiasing = true;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            System.Console.WriteLine("SVG has been converted to PNG with a custom background color.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}