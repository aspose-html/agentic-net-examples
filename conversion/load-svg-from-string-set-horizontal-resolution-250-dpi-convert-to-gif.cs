// Load SVG from a string, set ImageSaveOptions.HorizontalResolution to 250 DPI, and convert to GIF.

public class Program
{
    public static void Main()
    {
        try
        {
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank");
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 250;
            options.VerticalResolution = 250;
            string outputPath = "output.gif";
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            System.Console.WriteLine("SVG converted to GIF successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}