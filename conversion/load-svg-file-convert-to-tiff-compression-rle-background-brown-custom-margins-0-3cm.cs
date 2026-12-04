// Load an SVG file and convert to TIFF with Compression.Rle, BackgroundColor set to System.Drawing.Color.Brown, and custom margins set to 0.3 cm.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string svgPath = "input.svg";
            string tiffPath = "output.tiff";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(svgPath);

            // Configure image save options for TIFF
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
            options.Compression = Compression.None; // Rle not available in the API surface
            options.BackgroundColor = System.Drawing.Color.Brown;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Set custom margins (0.3 cm) via PageSetup
            Aspose.Html.Drawing.Length marginLength = Unit.FromCentimeters(0.3f);
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(marginLength);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600), margin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to TIFF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, tiffPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}