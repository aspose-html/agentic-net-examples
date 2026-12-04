// Convert an animated SVG to a static GIF while setting ImageSaveOptions.HorizontalResolution to 200 DPI for clearer frame capture.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "animated.svg";
            string outputPath = "output.gif";

            if (!System.IO.File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""50"" cy=""50"" r=""40"" fill=""red"">
    <animate attributeName=""r"" from=""10"" to=""40"" dur=""1s"" repeatCount=""indefinite"" />
  </circle>
</svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("Conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}