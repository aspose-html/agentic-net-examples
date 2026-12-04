// Generate a JPEG from SVG with UseAntialiasing disabled and a dark background color.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG content
            string svgPath = "sample.svg";
            string svgContent = @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
  <circle cx='100' cy='100' r='80' fill='red' />
</svg>";
            File.WriteAllText(svgPath, svgContent);

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = false;
            options.BackgroundColor = Color.Black;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Convert SVG to JPEG
            string outputPath = "output.jpg";
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to JPEG at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}