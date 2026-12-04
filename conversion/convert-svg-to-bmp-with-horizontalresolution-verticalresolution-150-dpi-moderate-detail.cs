// Convert SVG to BMP with both HorizontalResolution and VerticalResolution set to 150 DPI for moderate detail.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "sample.svg";
            string savePath = "output.bmp";

            if (!File.Exists(documentPath))
            {
                File.WriteAllText(documentPath,
                    "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>" +
                    "<rect width='100' height='100' fill='red'/></svg>");
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);
            Console.WriteLine($"SVG has been converted to BMP at '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}