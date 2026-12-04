// Extract text from ".article p" elements using document.QuerySelectorAll('.article p') and save to article_paragraphs.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = @"<html><body>
                <div class='article'>
                    <p>First paragraph.</p>
                    <p>Second paragraph.</p>
                </div>
                </body></html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Select all <p> elements inside elements with class 'article'
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll(".article p");

            var paragraphs = new List<string>();
            foreach (Aspose.Html.Dom.Node node in nodeList)
            {
                paragraphs.Add(node.TextContent);
            }

            // Save extracted text to a file
            string outputPath = "article_paragraphs.txt";
            File.WriteAllLines(outputPath, paragraphs);

            Console.WriteLine($"Extracted {paragraphs.Count} paragraphs to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}