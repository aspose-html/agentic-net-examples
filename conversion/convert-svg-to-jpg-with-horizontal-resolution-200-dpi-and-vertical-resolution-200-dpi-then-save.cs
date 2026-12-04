// Convert an SVG file to JPG with HorizontalResolution 200 DPI and VerticalResolution 200 DPI, then save.

using System;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string svgPath = "sample.svg";
                string outputPath = "output.jpg";

                // Create a minimal SVG file if it does not exist
                if (!System.IO.File.Exists(svgPath))
                {
                    System.IO.File.WriteAllText(svgPath,
                        "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>" +
                        "<rect width='200' height='200' fill='red'/></svg>");
                }

                Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 200;
                options.VerticalResolution = 200;
                options.BackgroundColor = System.Drawing.Color.White;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

                Console.WriteLine("SVG has been successfully converted to JPG.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}