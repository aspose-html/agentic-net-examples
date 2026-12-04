// Convert an SVG file to JPG with BackgroundColor set to LightGray and save the image.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG file path and output JPG file path
            System.String inputPath = "sample.svg";
            System.String outputPath = "output.jpg";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                System.String svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""red"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""green"" />
</svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Configure image save options for JPEG
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.LightGray;

            // Convert SVG to JPG
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to JPG at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}