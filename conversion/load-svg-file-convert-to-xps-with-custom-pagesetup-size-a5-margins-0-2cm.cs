// Load an SVG file and convert to XPS with a custom PageSetup size A5 and margins set to 0.2 cm.

using System;
using System.IO;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.svg";
            string outputPath = "output.xps";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""50"" cy=""50"" r=""40"" stroke=""green"" stroke-width=""4"" fill=""yellow"" />
</svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Load the SVG document
            using (SVGDocument document = new SVGDocument(sourcePath))
            {
                // Prepare XPS save options
                XpsSaveOptions options = new XpsSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.AliceBlue;

                // A5 size in points (approx 420 x 595)
                int width = 420;
                int height = 595;

                // Margins: 0.2 cm converted to Length
                Margin margin = new Margin(Unit.FromCentimeters(0.2));

                // Create page setup
                Page page = new Page(new Size(width, height), margin);
                options.PageSetup.AnyPage = page;

                // Convert SVG to XPS
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }

            System.Console.WriteLine("SVG has been successfully converted to XPS at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}