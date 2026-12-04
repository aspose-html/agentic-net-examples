// Load SVG content from a string variable and convert to TIFF with resolution set to 200 DPI and UseAntialiasing true.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgContent);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;
            options.UseAntialiasing = true;
            string outputPath = "output.tiff";
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            Console.WriteLine("SVG converted to TIFF successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}