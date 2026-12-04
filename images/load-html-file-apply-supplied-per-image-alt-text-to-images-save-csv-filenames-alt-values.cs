// Load an HTML file, apply supplied per-image alt text to images, then save a CSV of filenames and alt values.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string htmlPath = "sample.html";
            string outputHtmlPath = "modified.html";
            string csvPath = "images.csv";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""image1.png"">
    <img src=""image2.jpg"" alt="""">
    <img src=""image3.gif"">
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Mapping of image filenames to desired alt text
            var altTexts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "image1.png", "First image description" },
                { "image2.jpg", "Second image description" },
                { "image3.gif", "Third image description" }
            };

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Prepare CSV lines
            var csvLines = new List<string>();
            csvLines.Add("Filename,AltText");

            // Process each image
            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string src = img.GetAttribute("src") ?? string.Empty;
                    string filename = Path.GetFileName(src);

                    string alt;
                    if (altTexts.TryGetValue(filename, out alt))
                    {
                        // Apply supplied alt text
                        img.SetAttribute("alt", alt);
                    }
                    else
                    {
                        // Keep existing alt or empty if none
                        alt = img.GetAttribute("alt") ?? string.Empty;
                    }

                    // Escape commas in alt text
                    string escapedAlt = alt.Replace("\"", "\"\""); // double quotes for CSV
                    if (escapedAlt.Contains(",") || escapedAlt.Contains("\""))
                    {
                        escapedAlt = $"\"{escapedAlt}\"";
                    }

                    csvLines.Add($"{filename},{escapedAlt}");
                }
            }

            // Save the modified HTML
            document.Save(outputHtmlPath);

            // Write CSV file
            File.WriteAllLines(csvPath, csvLines);

            Console.WriteLine("Processing completed successfully.");
            Console.WriteLine($"Modified HTML saved to: {outputHtmlPath}");
            Console.WriteLine($"CSV report saved to: {csvPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}