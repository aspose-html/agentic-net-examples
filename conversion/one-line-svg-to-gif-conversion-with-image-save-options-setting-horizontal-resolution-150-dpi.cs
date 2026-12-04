// Perform one-line conversion of SVG to GIF using Converter.ConvertSVG with ImageSaveOptions that set HorizontalResolution to 150 DPI.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input SVG file
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Define output GIF file
            string outputPath = "output.gif";

            // Configure image save options with GIF format and 150 DPI horizontal resolution
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 150;

            // Perform one-line SVG to GIF conversion
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}