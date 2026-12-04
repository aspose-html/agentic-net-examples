// Load an SVG file and convert to TIFF with a custom PageSetup size and zero margins.

using System;
using System.IO;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string documentPath = "input.svg";
            string savePath = "output.tiff";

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

            // Prepare image save options for TIFF
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
            options.Compression = Compression.None;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Define custom page size and zero margins
            Size pageSize = new Size(800, 600); // width, height in points
            Margin zeroMargin = new Margin(0, 0, 0, 0);
            Page page = new Page(pageSize, zeroMargin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to TIFF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Input SVG: {Path.GetFullPath(documentPath)}");
            Console.WriteLine($"Output TIFF: {Path.GetFullPath(savePath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}