// Provide an option to rename saved SVG files using a pattern that includes the source page domain and an index.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create minimal sample SVG files
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"green\" stroke-width=\"4\" fill=\"yellow\" /></svg>";
            string samplePath1 = Path.GetFullPath("sample1.svg");
            string samplePath2 = Path.GetFullPath("sample2.svg");
            File.WriteAllText(samplePath1, svgContent);
            File.WriteAllText(samplePath2, svgContent);

            // Source SVG file paths
            string[] sourcePaths = new string[] { samplePath1, samplePath2 };

            int index = 1;
            foreach (string sourcePath in sourcePaths)
            {
                // Determine domain (host) from the source URI; fallback to "local" for file paths
                Uri sourceUri = new Uri(sourcePath);
                string domain = string.IsNullOrEmpty(sourceUri.Host) ? "local" : sourceUri.Host;

                // Build output file name using pattern: {domain}_{index}.svg
                string outputFileName = $"{domain}_{index}.svg";
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

                // Load SVG and save with new name
                using (Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(sourcePath))
                {
                    svgDoc.Save(outputPath);
                }

                Console.WriteLine($"Saved '{outputPath}'");
                index++;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}