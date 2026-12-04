// Convert an SVG file to JPG with ImageSaveOptions.HorizontalResolution set to 150 and VerticalResolution set to 150, then save.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                System.String svgPath = "sample.svg";
                System.String outputPath = "output.jpg";

                // Create a minimal SVG file if it does not exist
                if (!System.IO.File.Exists(svgPath))
                {
                    System.IO.File.WriteAllText(svgPath,
                        "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>" +
                        "<rect width='200' height='200' fill='red'/>" +
                        "</svg>");
                }

                // Load the SVG document
                Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

                // Configure image save options
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(
                    Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 150;
                options.VerticalResolution = 150;

                // Convert SVG to JPEG
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

                System.Console.WriteLine("SVG has been successfully converted to JPEG.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}