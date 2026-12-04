// Load SVG from file, set ImageSaveOptions.HorizontalResolution to 72 DPI, and convert to GIF for low-resolution output.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            string outputPath = "output.gif";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            // Load SVG document from file
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Configure image save options for low‑resolution GIF output
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 72;
            options.VerticalResolution = 72;

            // Convert SVG to GIF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            System.Console.WriteLine("SVG successfully converted to GIF: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}