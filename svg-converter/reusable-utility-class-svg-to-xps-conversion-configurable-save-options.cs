// Create a reusable utility class that encapsulates SVG to XPS conversion with configurable save options.

using System;
using System.IO;

class SvgToXpsConverter
{
    public static void Convert(string sourcePath, string outputPath, int horizontalResolution, int verticalResolution, Aspose.Html.Drawing.Page page = null)
    {
        using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(sourcePath))
        {
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.HorizontalResolution = horizontalResolution;
            options.VerticalResolution = verticalResolution;
            if (page != null)
            {
                options.PageSetup.AnyPage = page;
            }
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.svg";
            string outputPath = "output.xps";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""100"" cy=""100"" r=""80"" fill=""green"" stroke=""black"" stroke-width=""2""/>
</svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Define page size and margins (800x600 points, 10 points margin on each side)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(800, 600);
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(10, 10, 10, 10);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);

            // Perform conversion with 300 DPI resolution
            SvgToXpsConverter.Convert(sourcePath, outputPath, 300, 300, page);

            Console.WriteLine("SVG has been successfully converted to XPS: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion: " + ex.Message);
        }
    }
}