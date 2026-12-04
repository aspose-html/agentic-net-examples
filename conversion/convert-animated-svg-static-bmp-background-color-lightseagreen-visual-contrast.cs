// Convert an animated SVG to a static BMP while setting background color to LightSeaGreen for visual contrast.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string documentPath = "sample.svg";
            string savePath = "output.bmp";

            // Create a minimal animated SVG if it does not exist
            if (!File.Exists(documentPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>" +
                                    "<circle cx='50' cy='50' r='40' fill='red'>" +
                                    "<animate attributeName='r' from='10' to='40' dur='1s' repeatCount='indefinite' />" +
                                    "</circle></svg>";
                File.WriteAllText(documentPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(documentPath);

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = Color.LightSeaGreen;
            options.UseAntialiasing = true;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine("SVG has been converted to BMP successfully: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}