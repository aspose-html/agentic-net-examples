// Measure conversion performance when converting SVG to TIFF with different compression settings across a large dataset.

using System;
using System.IO;
using System.Diagnostics;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

namespace SvgToTiffPerformance
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Define input and output folders
                string inputFolder = "InputSvgs";
                string outputFolder = "OutputTiffs";

                // Ensure output folder exists
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                // Get all SVG files in the input folder
                string[] svgFiles = Directory.GetFiles(inputFolder, "*.svg");
                int totalFiles = svgFiles.Length;
                if (totalFiles == 0)
                {
                    Console.WriteLine("No SVG files found in the input folder.");
                    return;
                }

                // Define compression settings to test
                var compressions = new (string Name, Compression Value)[]
                {
                    ("None", Compression.None),
                    ("Lzw", Compression.LZW)
                };

                // Create subfolders for each compression type
                foreach (var comp in compressions)
                {
                    string compFolder = Path.Combine(outputFolder, comp.Name);
                    if (!Directory.Exists(compFolder))
                        Directory.CreateDirectory(compFolder);
                }

                // Process each SVG file
                for (int i = 0; i < totalFiles; i++)
                {
                    string svgPath = svgFiles[i];
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(svgPath);

                    using (SVGDocument document = new SVGDocument(svgPath))
                    {
                        foreach (var comp in compressions)
                        {
                            string compFolder = Path.Combine(outputFolder, comp.Name);
                            string tiffPath = Path.Combine(compFolder, fileNameWithoutExt + ".tiff");

                            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
                            options.Compression = comp.Value;
                            options.HorizontalResolution = 300;
                            options.VerticalResolution = 300;

                            Stopwatch sw = Stopwatch.StartNew();
                            Aspose.Html.Converters.Converter.ConvertSVG(document, options, tiffPath);
                            sw.Stop();

                            Console.WriteLine($"File {i + 1}/{totalFiles}: '{Path.GetFileName(svgPath)}' -> {comp.Name} compression took {sw.ElapsedMilliseconds} ms");
                        }
                    }
                }

                Console.WriteLine("Conversion performance measurement completed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}