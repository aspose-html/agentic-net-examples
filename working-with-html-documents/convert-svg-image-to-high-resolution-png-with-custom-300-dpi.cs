// Convert an SVG image to a high‑resolution PNG file with a custom 300 DPI setting.

using System;

namespace SvgToPngExample
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Input SVG file path
                string svgPath = "sample.svg";
                // Output PNG file path
                string pngPath = "output.png";

                // Create a minimal SVG file if it does not exist
                if (!System.IO.File.Exists(svgPath))
                {
                    string sampleSvg = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='green' /></svg>";
                    System.IO.File.WriteAllText(svgPath, sampleSvg);
                }

                // Load the SVG document
                Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

                // Configure image save options with 300 DPI
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.UseAntialiasing = true;
                options.BackgroundColor = System.Drawing.Color.White;

                // Convert SVG to high‑resolution PNG
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, pngPath);

                Console.WriteLine("SVG has been successfully converted to PNG at: " + pngPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error during conversion: " + ex.Message);
            }
        }
    }
}