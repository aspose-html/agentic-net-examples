// Load an SVG file and convert to TIFF with Compression.Rle and BackgroundColor set to System.Drawing.Color.Yellow.

using System;
using System.IO;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string svgPath = "input.svg";
            string tiffPath = "output.tiff";

            if (!File.Exists(svgPath))
            {
                string sampleSvg = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""100"" height=""100"" fill=""blue"" />
</svg>";
                File.WriteAllText(svgPath, sampleSvg);
            }

            using (SVGDocument document = new SVGDocument(svgPath))
            {
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
                options.Compression = Compression.Rle;
                options.BackgroundColor = System.Drawing.Color.Yellow;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, tiffPath);
            }

            Console.WriteLine("SVG has been successfully converted to TIFF at: " + tiffPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}