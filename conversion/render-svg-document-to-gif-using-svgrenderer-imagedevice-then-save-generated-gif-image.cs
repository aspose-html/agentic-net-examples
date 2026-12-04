// Render an SVG document to GIF using SvgRenderer and ImageDevice, then save the generated GIF image.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output GIF paths
            string svgPath = "sample.svg";
            string outputPath = "output.gif";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""100"" cy=""100"" r=""80"" fill=""green"" stroke=""black"" stroke-width=""2"" />
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Set image save options for GIF format
            var saveOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Convert SVG to GIF using the Converter API
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, saveOptions, outputPath);

            Console.WriteLine("SVG has been successfully rendered to GIF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}