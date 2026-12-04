// Expose a public API method that returns a collection of file paths for all extracted SVGs from a given URL.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            IEnumerable<string> svgFiles = ExtractSvgFiles(url);
            Console.WriteLine("Extracted SVG files:");
            foreach (string path in svgFiles)
            {
                Console.WriteLine(path);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public static IEnumerable<string> ExtractSvgFiles(string url)
    {
        var extractedPaths = new List<string>();

        // Load the HTML document from the URL
        var document = new Aspose.Html.HTMLDocument(url);

        // Get all <svg> elements
        Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");

        // Prepare output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "ExtractedSvgs");
        Directory.CreateDirectory(outputDir);

        for (int i = 0; i < svgs.Length; i++)
        {
            // Cast to HTMLElement to access OuterHTML
            var element = svgs[i] as Aspose.Html.HTMLElement;
            if (element == null)
                continue;

            string svgContent = element.OuterHTML;

            string fileName = $"{i}.svg";
            string filePath = Path.Combine(outputDir, fileName);
            File.WriteAllText(filePath, svgContent);
            extractedPaths.Add(filePath);
        }

        return extractedPaths;
    }
}