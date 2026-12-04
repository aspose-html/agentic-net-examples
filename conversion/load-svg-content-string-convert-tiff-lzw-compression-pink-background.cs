// Load SVG content from a string variable and convert to TIFF with Compression.LZW and BackgroundColor set to System.Drawing.Color.Pink.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // SVG content as a string
            string svgContent = @"<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg""><rect width=""200"" height=""200"" fill=""blue""/></svg>";

            // Prepare input and output paths
            string inputPath = "sample.svg";
            string outputPath = "output.tiff";

            // Ensure any previous files are removed
            if (File.Exists(inputPath)) File.Delete(inputPath);
            if (File.Exists(outputPath)) File.Delete(outputPath);

            // Write SVG content to a temporary file
            File.WriteAllText(inputPath, svgContent);

            // Load the SVG document
            using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath))
            {
                // Configure image save options for TIFF
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.Compression = Aspose.Html.Rendering.Image.Compression.LZW;
                options.BackgroundColor = System.Drawing.Color.Pink;

                // Convert SVG to TIFF
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }

            Console.WriteLine($"SVG has been successfully converted to TIFF: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}