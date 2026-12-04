// Render an animated SVG as a static GIF image using default conversion settings.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output GIF paths
            string svgPath = "animated.svg";
            string gifPath = "output.gif";

            // Create a minimal animated SVG if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""50"" cy=""50"" r=""40"" fill=""red"">
    <animate attributeName=""fill"" values=""red;blue;green;red"" dur=""4s"" repeatCount=""indefinite"" />
  </circle>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Set up image save options for GIF format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Convert the SVG to a static GIF image using default settings
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, gifPath);

            Console.WriteLine($"SVG has been successfully converted to GIF: {gifPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}