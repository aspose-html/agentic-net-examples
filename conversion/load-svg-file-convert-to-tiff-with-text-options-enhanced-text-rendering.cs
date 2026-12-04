// Load an SVG file and convert to TIFF with ImageSaveOptions.Text configured for enhanced text rendering.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                File.WriteAllText(svgPath,
                    "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>" +
                    "<rect width='100' height='100' fill='red'/></svg>");
            }

            string tiffPath = "output.tiff";

            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
            options.Compression = Compression.None;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.UseAntialiasing = true;

            SVGDocument document = new SVGDocument(svgPath);
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, tiffPath);

            Console.WriteLine("SVG has been successfully converted to TIFF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}