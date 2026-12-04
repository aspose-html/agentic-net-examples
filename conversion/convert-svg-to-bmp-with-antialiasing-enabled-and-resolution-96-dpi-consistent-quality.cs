// Convert SVG to BMP with UseAntialiasing enabled and resolution set to 96 DPI for consistent quality.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output BMP paths
            string documentPath = "sample.svg";
            string savePath = "output.bmp";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(documentPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange"" />
</svg>";
                File.WriteAllText(documentPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(documentPath);

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = Color.White;
            options.UseAntialiasing = true;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine($"SVG has been successfully converted to BMP at '{Path.GetFullPath(savePath)}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}