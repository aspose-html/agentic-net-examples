// Extract aside paragraph text from "aside p" using document.QuerySelectorAll('aside p') and save to aside_paragraphs.txt.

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
            // Sample HTML content with <aside> paragraphs
            string htmlContent = @"
                <html>
                    <body>
                        <aside>
                            <p>First aside paragraph.</p>
                            <p>Second aside paragraph.</p>
                        </aside>
                        <p>Paragraph outside aside.</p>
                    </body>
                </html>";

            // Load HTML from string (base URI is not needed for this example)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <aside> <p> elements
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("aside p");

            var paragraphs = new List<string>();
            for (int i = 0; i < nodeList.Length; i++)
            {
                var node = nodeList[i];
                if (node != null)
                {
                    paragraphs.Add(node.TextContent);
                }
            }

            // Save extracted texts to a file
            string outputPath = "aside_paragraphs.txt";
            File.WriteAllLines(outputPath, paragraphs);

            Console.WriteLine($"Extracted {paragraphs.Count} paragraph(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}