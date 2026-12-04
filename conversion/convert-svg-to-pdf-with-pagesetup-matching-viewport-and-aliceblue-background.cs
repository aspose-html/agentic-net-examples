// Convert an SVG file to PDF with PageSetup matching SVG viewport and BackgroundColor set to AliceBlue, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.svg";
            string outputPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"400\" height=\"300\"><rect width=\"100%\" height=\"100%\" fill=\"red\"/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Retrieve viewport size from the root <svg> element
            Aspose.Html.Dom.Element root = document.RootElement as Aspose.Html.Dom.Element;
            int width = 800;  // fallback width
            int height = 600; // fallback height

            if (root != null)
            {
                string widthAttr = root.GetAttribute("width");
                string heightAttr = root.GetAttribute("height");
                int parsedWidth, parsedHeight;
                if (int.TryParse(widthAttr, out parsedWidth))
                    width = parsedWidth;
                if (int.TryParse(heightAttr, out parsedHeight))
                    height = parsedHeight;
            }

            // Configure PDF rendering options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.BackgroundColor = System.Drawing.Color.AliceBlue;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(width, height));

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to PDF: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}