// Convert an SVG file to PNG preserving transparency while setting background color to transparent.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.svg";
            string outputPath = "output.png";

            if (!System.IO.File.Exists(sourcePath))
            {
                string minimalSvg = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect width=""200"" height=""200"" fill=""none"" stroke=""black""/>
  <circle cx=""100"" cy=""100"" r=""80"" fill=""red""/>
</svg>";
                System.IO.File.WriteAllText(sourcePath, minimalSvg);
            }

            using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(sourcePath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;
                options.BackgroundColor = System.Drawing.Color.Transparent;
                options.UseAntialiasing = true;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }

            Console.WriteLine($"SVG converted to PNG successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}