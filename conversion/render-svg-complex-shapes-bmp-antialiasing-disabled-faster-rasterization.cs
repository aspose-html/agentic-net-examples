// Render an SVG with complex shapes to BMP using antialiasing disabled for faster rasterization.

using System;
using System.IO;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output BMP paths
            string svgPath = "sample.svg";
            string bmpPath = "output.bmp";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
<rect x='10' y='10' width='180' height='180' fill='red' />
<circle cx='100' cy='100' r='80' fill='green' />
<polygon points='100,10 40,180 190,60 10,60 160,180' fill='blue' />
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(svgPath);

            // Configure image save options for BMP format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            options.UseAntialiasing = false; // Disable antialiasing for faster rasterization

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, bmpPath);

            Console.WriteLine("SVG has been successfully rendered to BMP at: " + Path.GetFullPath(bmpPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}