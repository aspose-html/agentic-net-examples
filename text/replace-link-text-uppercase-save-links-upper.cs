// Replace each link text in Links collection with uppercase and save as links_upper.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "sample.html";
            string outputPath = "links_upper.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<p>Here are some links:</p>
<a href=""https://example.com/page1"">First Link</a><br/>
<a href=""https://example.com/page2"">Second Link</a>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all links in the document
            Aspose.Html.Collections.HTMLCollection links = document.Links;

            // Replace each link's text with its uppercase version
            for (int i = 0; i < links.Length; i++)
            {
                Aspose.Html.Dom.Element link = links[i] as Aspose.Html.Dom.Element;
                if (link != null)
                {
                    string text = link.TextContent;
                    if (!string.IsNullOrEmpty(text))
                    {
                        link.TextContent = text.ToUpperInvariant();
                    }
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}