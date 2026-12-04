// Load an SVG file and convert to TIFF with Compression.CCITT3 and BackgroundColor set to System.Drawing.Color.Cyan.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "input.svg";
            string tiffPath = "output.tiff";

            // Ensure the input SVG exists; create a minimal one if not.
            if (!System.IO.File.Exists(svgPath))
            {
                System.IO.File.WriteAllText(svgPath, "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
            }

            using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.Compression = Aspose.Html.Rendering.Image.Compression.CCITT3;
                options.BackgroundColor = System.Drawing.Color.Cyan;
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, tiffPath);
            }

            Console.WriteLine("SVG successfully converted to TIFF at: " + tiffPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}