// Convert SVG to BMP with background color set to System.Drawing.Color.Purple and resolution 180 DPI for vivid output.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "input.svg";
            string savePath = "output.bmp";

            var document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 180;
            options.VerticalResolution = 180;
            options.BackgroundColor = System.Drawing.Color.Purple;
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);
            Console.WriteLine("SVG successfully converted to BMP.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}