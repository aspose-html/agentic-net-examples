// Perform one-line conversion of SVG to GIF with ImageSaveOptions that set BackgroundColor to LightPink and UseAntialiasing true.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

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
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><circle cx=""50"" cy=""50"" r=""40"" fill=""red""/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Configure image save options for GIF
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            options.BackgroundColor = System.Drawing.Color.LightPink;
            options.UseAntialiasing = true;

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine($"SVG has been successfully converted to GIF: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}