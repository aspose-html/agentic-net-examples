// Batch convert SVG icons to PNG format at 128 px size for mobile application assets.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG files (hardcoded sample list)
            string[] svgFiles = new string[]
            {
                "icon1.svg",
                "icon2.svg",
                "icon3.svg"
            };

            // Ensure sample SVG files exist (minimal placeholder content)
            foreach (string svgPath in svgFiles)
            {
                if (!File.Exists(svgPath))
                {
                    string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""128"" height=""128""><rect width=""128"" height=""128"" fill=""#007ACC""/></svg>";
                    File.WriteAllText(svgPath, minimalSvg);
                }
            }

            // Create output directory
            string outputDir = "output";
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Convert each SVG to PNG with 128 px size (using resolution settings)
            foreach (string svgPath in svgFiles)
            {
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(svgPath);
                string pngPath = Path.Combine(outputDir, fileNameWithoutExt + ".png");

                // Configure image save options
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                options.HorizontalResolution = 128;
                options.VerticalResolution = 128;
                options.UseAntialiasing = true;
                options.BackgroundColor = Color.Transparent;

                // Perform conversion: source path, base URI, options, output path
                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, ".", options, pngPath);

                Console.WriteLine("Converted '" + svgPath + "' to '" + pngPath + "'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}