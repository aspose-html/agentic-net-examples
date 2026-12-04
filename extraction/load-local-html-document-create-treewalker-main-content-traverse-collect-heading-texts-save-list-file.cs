// Load a local HTML document, create a TreeWalker for the main content, traverse and collect all heading texts, and save them to a list file.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "headings.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h1>Title 1</h1>
<p>Some paragraph.</p>
<h2>Subtitle 1</h2>
<div>
    <h3>Section 1</h3>
    <h4>Subsection</h4>
</div>
<h5>Minor Heading</h5>
<h6>Small Heading</h6>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a TreeWalker for element nodes starting from the body
            Aspose.Html.Dom.Traversal.ITreeWalker walker = document.CreateTreeWalker(
                document.Body,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                null);

            // Collect heading texts
            List<string> headings = new List<string>();

            // Helper local function to determine if an element is a heading (h1-h6)
            bool IsHeading(Aspose.Html.HTMLElement element)
            {
                string tag = element.TagName.ToLower();
                return tag.Length == 2 && tag[0] == 'h' && tag[1] >= '1' && tag[1] <= '6';
            }

            // Check the current node (the root)
            Aspose.Html.HTMLElement current = walker.CurrentNode as Aspose.Html.HTMLElement;
            if (current != null && IsHeading(current))
            {
                headings.Add(current.TextContent.Trim());
            }

            // Walk through the document
            while ((current = walker.NextNode() as Aspose.Html.HTMLElement) != null)
            {
                if (IsHeading(current))
                {
                    headings.Add(current.TextContent.Trim());
                }
            }

            // Save the collected headings to a text file
            File.WriteAllLines(outputPath, headings);

            Console.WriteLine($"Collected {headings.Count} heading(s) and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}