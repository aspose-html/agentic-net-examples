// Log each SVG to TIFF conversion, noting compression type and resulting file dimensions.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input directory and sample SVG file
            string inputDir = "InputSvgs";
            if (!Directory.Exists(inputDir))
                Directory.CreateDirectory(inputDir);

            string svgPath = Path.Combine(inputDir, "sample.svg");
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""100"" fill=""blue"" />
</svg>";
            File.WriteAllText(svgPath, svgContent);

            // Prepare output directory
            string outputDir = "OutputTiffs";
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            // Load SVG document
            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Configure image save options for TIFF
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Define output TIFF path
            string tiffPath = Path.Combine(outputDir, "sample.tiff");

            // Convert SVG to TIFF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, tiffPath);

            // Retrieve resulting image dimensions
            using (var img = Image.FromFile(tiffPath))
            {
                int width = img.Width;
                int height = img.Height;
                Console.WriteLine($"Converted '{svgPath}' to '{tiffPath}'");
                Console.WriteLine($"Compression: {options.Compression}");
                Console.WriteLine($"Resulting dimensions: {width}x{height}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}