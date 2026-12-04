// Measure conversion time for converting 100 SVG files to BMP using a stopwatch and log results.

using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output folders
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "InputSvg");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "OutputBmp");

            // Ensure folders exist
            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Create sample SVG files if fewer than 100 exist
            string[] existingSvgs = Directory.GetFiles(inputFolder, "*.svg");
            int filesToCreate = 100 - existingSvgs.Length;
            for (int i = 0; i < filesToCreate; i++)
            {
                string samplePath = Path.Combine(inputFolder, $"sample_{existingSvgs.Length + i + 1}.svg");
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><rect width=""100"" height=""100"" fill=""red""/></svg>";
                File.WriteAllText(samplePath, svgContent);
            }

            // Get all SVG files
            string[] svgFiles = Directory.GetFiles(inputFolder, "*.svg");
            int total = svgFiles.Length;

            if (total == 0)
            {
                Console.WriteLine("No SVG files found to convert.");
                return;
            }

            // Start timing
            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < total; i++)
            {
                string svgPath = svgFiles[i];
                string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(svgPath) + ".bmp");

                using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;
                    options.BackgroundColor = Color.White;
                    options.UseAntialiasing = true;

                    Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
                }

                int percent = (i + 1) * 100 / total;
                Console.WriteLine($"Converted {i + 1}/{total} ({percent}%) - {Path.GetFileName(outputPath)}");
            }

            stopwatch.Stop();
            Console.WriteLine($"Conversion of {total} SVG files to BMP completed in {stopwatch.Elapsed.TotalSeconds:F2} seconds.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}