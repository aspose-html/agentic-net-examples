// Load SVG from file, set ImageSaveOptions.VerticalResolution to 72 DPI, and convert to BMP for low-resolution output.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "sample.svg";
            string savePath = "output.bmp";

            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath,
                    "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 72;
            options.VerticalResolution = 72;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);
            Console.WriteLine($"SVG converted to BMP at {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}