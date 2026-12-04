// Convert an SVG file to PNG with antialiasing disabled, olive background, and 150 DPI.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        string svgPath = "sample.svg";
        string pngPath = "output.png";

        // Create a minimal SVG file if it does not exist
        if (!File.Exists(svgPath))
        {
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""100"" cy=""100"" r=""80"" fill=""red"" />
</svg>";
            File.WriteAllText(svgPath, svgContent);
        }

        try
        {
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;
            options.BackgroundColor = System.Drawing.Color.Olive;
            options.UseAntialiasing = false;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, pngPath);

            Console.WriteLine("SVG has been successfully converted to PNG.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}