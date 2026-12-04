// Load SVG content from a string variable and convert to TIFF with a custom background color.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
            using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.BackgroundColor = System.Drawing.Color.LightBlue;
                string outputPath = "output.tiff";
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }
            Console.WriteLine("SVG converted to TIFF successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}