// Convert an SVG file to JPG with UseAntialiasing disabled and low resolution, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG path and create a minimal SVG file if it does not exist
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""100"" cy=""100"" r=""80"" fill=""green"" stroke=""black"" stroke-width=""2""/>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Define output JPEG path
            string outputPath = "output.jpg";

            // Configure image save options: JPEG format, low resolution, antialiasing disabled
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = false;
            options.HorizontalResolution = 72;
            options.VerticalResolution = 72;

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to JPEG at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}