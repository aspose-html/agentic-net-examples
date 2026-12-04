// Validate that saved image files are not corrupted by checking file signatures after write operation.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare folders
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "Input");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create a minimal SVG file
            string svgPath = Path.Combine(inputFolder, "sample.svg");
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='orange' />
  <circle cx='100' cy='100' r='80' fill='blue' />
</svg>";
            File.WriteAllText(svgPath, svgContent);

            // High‑resolution JPEG
            string highOutputPath = Path.Combine(outputFolder, "high.jpg");
            ImageSaveOptions highOptions = new ImageSaveOptions(ImageFormat.Jpeg);
            highOptions.HorizontalResolution = 300;
            highOptions.VerticalResolution = 300;
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, highOptions, highOutputPath);

            // Low‑resolution JPEG
            string lowOutputPath = Path.Combine(outputFolder, "low.jpg");
            ImageSaveOptions lowOptions = new ImageSaveOptions(ImageFormat.Jpeg);
            lowOptions.HorizontalResolution = 72;
            lowOptions.VerticalResolution = 72;
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, lowOptions, lowOutputPath);

            // Verify JPEG signatures (0xFF,0xD8,0xFF)
            bool highValid = CheckJpegSignature(highOutputPath);
            bool lowValid = CheckJpegSignature(lowOutputPath);

            if (highValid && lowValid)
            {
                Console.WriteLine("Both images are valid JPEG files.");
            }
            else
            {
                Console.WriteLine("One or more images are corrupted or not JPEG.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static bool CheckJpegSignature(string filePath)
    {
        byte[] signature = new byte[3];
        using (FileStream fs = File.OpenRead(filePath))
        {
            if (fs.Read(signature, 0, 3) < 3)
                return false;
        }
        return signature[0] == 0xFF && signature[1] == 0xD8 && signature[2] == 0xFF;
    }
}