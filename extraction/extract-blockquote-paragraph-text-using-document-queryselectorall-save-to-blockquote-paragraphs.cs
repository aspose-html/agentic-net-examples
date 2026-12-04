// Extract blockquote paragraph text from "blockquote p" using document.QuerySelectorAll('blockquote p') and save to blockquote_paragraphs.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with blockquote paragraphs
            string htmlContent = @"
                <html>
                    <body>
                        <blockquote>
                            <p>First blockquote paragraph.</p>
                            <p>Second blockquote paragraph.</p>
                        </blockquote>
                        <p>Regular paragraph.</p>
                    </body>
                </html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <blockquote> <p> elements
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("blockquote p");

            var lines = new List<string>();
            for (int i = 0; i < nodeList.Length; i++)
            {
                var node = nodeList[i];
                if (node is Aspose.Html.HTMLElement element)
                {
                    lines.Add(element.TextContent);
                }
            }

            // Save extracted texts to a file
            string outputPath = "blockquote_paragraphs.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Extracted {lines.Count} paragraph(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}