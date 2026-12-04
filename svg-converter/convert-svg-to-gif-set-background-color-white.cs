// Convert an SVG to GIF and set background color to white using ImageSaveOptions.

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
            // Define input SVG and output GIF paths
            string documentPath = "sample.svg";
            string outputPath = "output.gif";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(documentPath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><rect width=""200"" height=""200"" fill=""red""/></svg>";
                File.WriteAllText(documentPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(documentPath);

            // Configure image save options for GIF with white background
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            options.BackgroundColor = Color.White;
            options.UseAntialiasing = true;

            // Convert SVG to GIF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to GIF with a white background.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}