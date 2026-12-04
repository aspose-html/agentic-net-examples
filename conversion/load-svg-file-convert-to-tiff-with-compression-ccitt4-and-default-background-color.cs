// Load an SVG file and convert to TIFF with Compression.CCITT4 and default background color.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "input.svg";
            string tiffPath = "output.tiff";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(svgPath))
            {
                System.IO.File.WriteAllText(svgPath,
                    "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
            }

            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.CCITT4;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, tiffPath);

            Console.WriteLine($"SVG has been converted to TIFF: {tiffPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}