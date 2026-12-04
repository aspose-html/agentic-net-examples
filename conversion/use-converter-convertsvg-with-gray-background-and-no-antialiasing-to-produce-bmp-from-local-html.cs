// Using supplied local HTML, use Converter.ConvertSVG with ImageSaveOptions that set BackgroundColor to System.Drawing.Color.Gray and UseAntialiasing false to produce a BMP.

using System;
using System.IO;
using Aspose.Html.Converters;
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
            string outputPath = "output.bmp";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""red"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""green"" />
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            options.UseAntialiasing = false;
            options.BackgroundColor = System.Drawing.Color.Gray;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to BMP at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}