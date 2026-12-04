// Using supplied local HTML, use Converter.ConvertSVG(document, options, outputPath) to generate a GIF with both custom resolution 200 DPI and background color Gray.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "input.svg";
            string outputPath = "output.gif";

            if (!System.IO.File.Exists(htmlPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                System.IO.File.WriteAllText(htmlPath, svgContent);
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(htmlPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;
            options.BackgroundColor = System.Drawing.Color.Gray;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine($"SVG converted to GIF successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}