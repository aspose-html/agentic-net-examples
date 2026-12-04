// Using supplied local HTML, use Converter.ConvertSVG(document, options, outputPath) to produce a BMP with antialiasing disabled.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output BMP paths
            string inputPath = "sample.svg";
            string outputPath = "output.bmp";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect x=""10"" y=""10"" width=""180"" height=""180"" fill=""red"" stroke=""black"" stroke-width=""5""/>
</svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Configure image save options for BMP with antialiasing disabled
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.UseAntialiasing = false;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to BMP: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}