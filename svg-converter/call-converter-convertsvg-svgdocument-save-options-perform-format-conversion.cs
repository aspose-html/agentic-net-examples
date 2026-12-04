// Call Converter.ConvertSVG with SVGDocument and save options to perform format conversion.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare a minimal SVG file
            string svgPath = "sample.svg";
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""50"" cy=""50"" r=""40"" stroke=""green"" stroke-width=""4"" fill=""yellow"" />
</svg>";
            File.WriteAllText(svgPath, svgContent);

            // Define output image path
            string outputPath = "output.jpg";

            // Create image save options for JPEG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Perform SVG to JPEG conversion
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to JPEG: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}