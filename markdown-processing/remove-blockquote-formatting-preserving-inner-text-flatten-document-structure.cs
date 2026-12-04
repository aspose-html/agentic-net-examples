// Remove blockquote formatting while preserving the inner text to flatten document structure.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<p>Before blockquote.</p>
<blockquote>
    <p>Quoted text line 1.</p>
    <p>Quoted text line 2.</p>
</blockquote>
<p>After blockquote.</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Select all blockquote elements
            Aspose.Html.Collections.NodeList blockquotes = document.QuerySelectorAll("blockquote");

            // Unwrap each blockquote while preserving its inner content
            while (blockquotes.Length > 0)
            {
                // The Aspose.Html.Collections.NodeList is live; always process the first item
                HTMLElement blockquote = (HTMLElement)blockquotes[0];
                Node parent = blockquote.ParentNode;

                // Move all child nodes of the blockquote before the blockquote element
                while (blockquote.FirstChild != null)
                {
                    Node child = blockquote.FirstChild;
                    blockquote.RemoveChild(child);
                    parent.InsertBefore(child, blockquote);
                }

                // Remove the now-empty blockquote element
                parent.RemoveChild(blockquote);
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Blockquote elements have been removed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}