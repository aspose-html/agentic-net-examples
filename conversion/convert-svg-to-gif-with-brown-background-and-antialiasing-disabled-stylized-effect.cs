// Convert SVG to GIF with ImageSaveOptions.BackgroundColor set to System.Drawing.Color.Brown and antialiasing disabled for stylized effect.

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
            string svgPath = "sample.svg";
            string gifPath = "output.gif";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""100"" cy=""100"" r=""80"" fill=""red"" stroke=""black"" stroke-width=""5""/>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(svgPath);

            // Configure image save options for GIF
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            options.BackgroundColor = Color.Brown;
            options.UseAntialiasing = false;

            // Convert SVG to GIF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, gifPath);

            Console.WriteLine("SVG has been successfully converted to GIF at: " + Path.GetFullPath(gifPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}