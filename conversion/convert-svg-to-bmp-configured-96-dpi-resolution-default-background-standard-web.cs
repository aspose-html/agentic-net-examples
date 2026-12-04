// Convert SVG to BMP with ImageSaveOptions configured for 96 DPI resolution and default background for standard web use.

using System;

class Program
{
    static void Main()
    {
        try
        {
            System.String documentPath = "input.svg";
            System.String savePath = "output.bmp";

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.White;
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            System.Console.WriteLine("SVG has been successfully converted to BMP.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}