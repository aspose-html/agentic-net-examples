// Convert an SVG file to PNG with maroon background and antialiasing enabled.

using System;

namespace SvgToPngExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string documentPath = "input.svg";
                string outputPath = "output.png";

                // Create a minimal SVG file if it does not exist
                if (!System.IO.File.Exists(documentPath))
                {
                    System.IO.File.WriteAllText(documentPath,
                        "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"blue\"/></svg>");
                }

                Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                options.BackgroundColor = System.Drawing.Color.Maroon;
                options.UseAntialiasing = true;
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
                Console.WriteLine($"SVG converted to PNG successfully: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}