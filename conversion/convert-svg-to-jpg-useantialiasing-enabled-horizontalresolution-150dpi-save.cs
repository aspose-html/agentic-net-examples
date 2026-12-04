// Convert an SVG file to JPG with UseAntialiasing enabled and HorizontalResolution set to 150 DPI, then save.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input SVG file path
            string svgPath = "sample.svg";
            // Output JPG file path
            string jpgPath = "output.jpg";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange"" />
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            // Convert SVG to JPG
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, jpgPath);

            Console.WriteLine("SVG has been successfully converted to JPG: " + jpgPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}