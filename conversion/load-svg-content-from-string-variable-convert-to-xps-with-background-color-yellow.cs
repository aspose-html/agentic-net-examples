// Load SVG content from a string variable and convert to XPS with BackgroundColor set to System.Drawing.Color.Yellow.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // SVG content as a string
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""blue"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""red"" />
</svg>";

            // Write SVG content to a temporary file
            string sourcePath = Path.Combine(Path.GetTempPath(), "sample.svg");
            File.WriteAllText(sourcePath, svgContent);

            // Define output XPS file path
            string outputPath = Path.Combine(Path.GetTempPath(), "output.xps");

            // Load SVG document from file and convert to XPS with yellow background
            using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(sourcePath))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.Yellow;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }

            Console.WriteLine($"SVG successfully converted to XPS at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}