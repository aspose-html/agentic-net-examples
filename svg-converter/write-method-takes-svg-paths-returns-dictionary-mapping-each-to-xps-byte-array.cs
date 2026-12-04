// Write a method that takes SVG paths and returns a dictionary mapping each to its XPS byte array.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG files
            string tempDir = Path.Combine(Path.GetTempPath(), "AsposeSvgSamples");
            Directory.CreateDirectory(tempDir);

            var svgPaths = new List<string>();
            for (int i = 1; i <= 2; i++)
            {
                string svgPath = Path.Combine(tempDir, $"sample{i}.svg");
                File.WriteAllText(svgPath, GetSampleSvgContent(i));
                svgPaths.Add(svgPath);
            }

            // Convert SVGs to XPS byte arrays
            Dictionary<string, byte[]> result = ConvertSvgsToXps(svgPaths);

            // Output result sizes
            foreach (var kvp in result)
            {
                Console.WriteLine($"SVG: {Path.GetFileName(kvp.Key)} => XPS bytes: {kvp.Value.Length}");
            }

            // Cleanup temporary files
            foreach (var path in svgPaths)
            {
                File.Delete(path);
            }
            Directory.Delete(tempDir, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static Dictionary<string, byte[]> ConvertSvgsToXps(IEnumerable<string> svgPaths)
    {
        var map = new Dictionary<string, byte[]>();
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeXpsOutput");
        Directory.CreateDirectory(outputDir);

        foreach (string svgPath in svgPaths)
        {
            // Prepare XPS save options
            XpsSaveOptions options = new XpsSaveOptions();

            // Define output file path
            string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(svgPath) + ".xps");

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            // Read resulting XPS bytes
            byte[] bytes = File.ReadAllBytes(outputPath);
            map[svgPath] = bytes;

            // Cleanup the generated XPS file
            File.Delete(outputPath);
        }

        Directory.Delete(outputDir, true);
        return map;
    }

    private static string GetSampleSvgContent(int index)
    {
        // Simple SVG content with a rectangle; varies slightly by index
        return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect x=""{10 * index}"" y=""{10 * index}"" width=""100"" height=""100"" fill=""rgb({50 * index}, {100}, {150})"" />
</svg>";
    }
}