// Convert an SVG file to PNG with silver background and 200 DPI resolution.

public class Program
{
    public static void Main()
    {
        try
        {
            System.String svgPath = "sample.svg";
            System.String pngPath = "output.png";

            if (!System.IO.File.Exists(svgPath))
            {
                System.String svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;
            options.BackgroundColor = System.Drawing.Color.Silver;
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, pngPath);

            System.Console.WriteLine("SVG converted to PNG successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}