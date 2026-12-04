// Convert an SVG file to JPG with PageSetup matching SVG viewport and UseAntialiasing enabled, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            string svgPath = "sample.svg";
            // Output JPEG file path
            string jpgPath = "output.jpg";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(svgPath))
            {
                string minimalSvg = @"<svg width=""200"" height=""150"" xmlns=""http://www.w3.org/2000/svg""><rect width=""200"" height=""150"" fill=""red""/></svg>";
                System.IO.File.WriteAllText(svgPath, minimalSvg);
            }

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Retrieve viewport size from SVG attributes
            string widthAttr = svgDoc.RootElement.GetAttribute("width");
            string heightAttr = svgDoc.RootElement.GetAttribute("height");
            int width = 0;
            int height = 0;
            if (!int.TryParse(widthAttr, out width))
            {
                width = 800; // fallback width
            }
            if (!int.TryParse(heightAttr, out height))
            {
                height = 600; // fallback height
            }

            // Configure page size to match SVG viewport
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(width, height);
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(0, 0, 0, 0);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);

            // Set image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.PageSetup.AnyPage = page;

            // Convert SVG to JPEG
            Aspose.Html.Converters.Converter.ConvertSVG(svgDoc, options, jpgPath);

            Console.WriteLine("SVG has been successfully converted to JPEG: " + jpgPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}