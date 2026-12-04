// Render an SVG file as a PNG image, setting custom resolution and a white background color.

using System;
using System.IO;
using System.Drawing;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.svg";
                string outputPath = "output.png";

                // Create a minimal SVG file if it does not exist
                if (!File.Exists(inputPath))
                {
                    string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
                    File.WriteAllText(inputPath, svgContent);
                }

                // Load the SVG document
                Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

                // Configure image save options
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.UseAntialiasing = true;
                options.BackgroundColor = Color.White;

                // Convert SVG to PNG
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

                Console.WriteLine("SVG has been successfully rendered to PNG at: " + Path.GetFullPath(outputPath));
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}