// Log each SVG to GIF conversion, recording output file size and applied image quality settings.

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
            string inputFolder = "InputSvgs";
            string outputFolder = "OutputGifs";

            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Create a minimal sample SVG if none exist
            string[] existingSvgs = Directory.GetFiles(inputFolder, "*.svg");
            if (existingSvgs.Length == 0)
            {
                string sampleSvgPath = Path.Combine(inputFolder, "sample.svg");
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""50"" cy=""50"" r=""40"" stroke=""green"" stroke-width=""4"" fill=""yellow"" />
</svg>";
                File.WriteAllText(sampleSvgPath, svgContent);
            }

            string[] svgFiles = Directory.GetFiles(inputFolder, "*.svg");
            foreach (string svgPath in svgFiles)
            {
                string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(svgPath) + ".gif");

                // Configure image save options
                ImageSaveOptions options = new ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                // Perform conversion
                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

                // Log conversion details
                long fileSize = new FileInfo(outputPath).Length;
                Console.WriteLine($"Converted '{svgPath}' to '{outputPath}'. Size: {fileSize} bytes. HorizontalResolution: {options.HorizontalResolution}, VerticalResolution: {options.VerticalResolution}.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}