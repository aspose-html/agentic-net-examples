// Use a rendering device to convert SVG directly to PNG, setting ImageSaveOptions resolution to 250 DPI.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file and output PNG file paths
            System.String svgPath = "sample.svg";
            System.String pngPath = "output.png";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(svgPath))
            {
                System.IO.File.WriteAllText(svgPath,
                    "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>");
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Configure image save options with 250 DPI resolution
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 250;
            options.VerticalResolution = 250;
            options.BackgroundColor = System.Drawing.Color.White;
            options.UseAntialiasing = true;

            // Convert SVG directly to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, pngPath);

            Console.WriteLine("SVG has been successfully converted to PNG.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}