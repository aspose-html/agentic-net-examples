// Convert an animated SVG to a static GIF while disabling antialiasing for faster rendering.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            string outputPath = "output.gif";

            if (!File.Exists(svgPath))
            {
                string sampleSvg = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>" +
                                   "<rect width='100' height='100' fill='red'>" +
                                   "<animate attributeName='fill' values='red;blue;green;red' dur='3s' repeatCount='indefinite'/>" +
                                   "</rect></svg>";
                File.WriteAllText(svgPath, sampleSvg);
            }

            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            options.UseAntialiasing = false;

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine($"Converted SVG to GIF: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}