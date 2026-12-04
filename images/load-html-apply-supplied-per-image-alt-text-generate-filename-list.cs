// Load an HTML file, apply supplied per-image alt text to images, then generate a text file of filenames with alt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string inputHtmlPath = "input.html";
            string outputHtmlPath = "output.html";
            string outputTextPath = "image_alts.txt";

            // Ensure sample HTML exists
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""image1.png"">
    <img src=""image2.jpg"" alt="""">
    <img src=""image3.gif"">
</body>
</html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Mapping of image filenames to desired alt text
            var altMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "image1.png", "First sample image" },
                { "image2.jpg", "Second sample image" },
                { "image3.gif", "Third sample image" }
            };

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            var lines = new List<string>();

            // Process each image
            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string src = img.GetAttribute("src") ?? string.Empty;
                    string alt = img.GetAttribute("alt") ?? string.Empty;

                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        if (altMap.TryGetValue(src, out string newAlt))
                        {
                            img.SetAttribute("alt", newAlt);
                            alt = newAlt;
                        }
                        else
                        {
                            // Fallback: use filename without extension
                            string fallbackAlt = Path.GetFileNameWithoutExtension(src);
                            img.SetAttribute("alt", fallbackAlt);
                            alt = fallbackAlt;
                        }
                    }

                    lines.Add($"{src} - {alt}");
                }
            }

            // Save modified HTML
            document.Save(outputHtmlPath);

            // Write filenames with alt text to a text file
            File.WriteAllLines(outputTextPath, lines);

            Console.WriteLine("Processing completed successfully.");
            Console.WriteLine($"Modified HTML saved to: {outputHtmlPath}");
            Console.WriteLine($"Image alt list saved to: {outputTextPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}