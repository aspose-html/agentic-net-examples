// Convert an SVG to BMP with antialiasing enabled and verify image sharpness after conversion.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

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
                string svgContent = @"<?xml version='1.0' encoding='UTF-8'?>
<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
  <rect x='10' y='10' width='180' height='180' fill='red' stroke='black' stroke-width='5'/>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Configure image save options with BMP format and antialiasing
            var saveOptions = new ImageSaveOptions(ImageFormat.Bmp);
            saveOptions.UseAntialiasing = true;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, saveOptions, bmpPath);

            // Verify the resulting BMP image
            using (var bitmap = new Bitmap(bmpPath))
            {
                if (bitmap.Width > 0 && bitmap.Height > 0)
                {
                    Console.WriteLine($"Conversion succeeded. BMP dimensions: {bitmap.Width}x{bitmap.Height}");
                }
                else
                {
                    Console.WriteLine("Conversion resulted in an empty image.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}