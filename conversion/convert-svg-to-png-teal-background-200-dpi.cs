// Convert an SVG file to PNG with teal background and 200 DPI resolution.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            System.String inputPath = "sample.svg";
            System.String outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><circle cx='50' cy='50' r='40' stroke='black' stroke-width='3' fill='red' /></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;
            options.BackgroundColor = System.Drawing.Color.Teal;
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            Console.WriteLine("SVG successfully converted to PNG.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}