// Load article.html, collect body h2 and h3 headings, and output their text to headings.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "article.html";
            string outputPath = "headings.txt";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample Article</title></head>
<body>
<h2>First Heading</h2>
<p>Some paragraph.</p>
<h3>Subheading A</h3>
<h2>Second Heading</h2>
<h3>Subheading B</h3>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);
            var body = document.Body; // Aspose.Html.HTMLElement

            var headings = new List<string>();

            // Collect <h2> headings
            var h2Collection = body.GetElementsByTagName("h2");
            for (int i = 0; i < h2Collection.Length; i++)
            {
                var element = (Aspose.Html.HTMLElement)h2Collection[i];
                headings.Add(element.TextContent);
            }

            // Collect <h3> headings
            var h3Collection = body.GetElementsByTagName("h3");
            for (int i = 0; i < h3Collection.Length; i++)
            {
                var element = (Aspose.Html.HTMLElement)h3Collection[i];
                headings.Add(element.TextContent);
            }

            // Write headings to output file
            File.WriteAllLines(outputPath, headings);

            // Clean up
            document.Dispose();

            Console.WriteLine($"Extracted {headings.Count} headings to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}