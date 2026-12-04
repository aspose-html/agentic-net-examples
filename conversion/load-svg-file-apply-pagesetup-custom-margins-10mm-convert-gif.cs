// Load SVG from file, apply PageSetup with custom margins of 10 mm, and convert to GIF.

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
            // Define input SVG and output GIF paths
            string documentPath = "sample.svg";
            string savePath = "output.gif";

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

            // Define page size (in pixels) and margins (10 mm on each side)
            Size pageSize = new Size(800, 600);
            Length marginLength = Unit.FromMillimeters(10);
            Margin margin = new Margin(marginLength, marginLength, marginLength, marginLength);
            Page page = new Page(pageSize, margin);

            // Set up image save options for GIF format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            options.PageSetup.AnyPage = page;

            // Convert SVG to GIF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine("SVG has been successfully converted to GIF at: " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}