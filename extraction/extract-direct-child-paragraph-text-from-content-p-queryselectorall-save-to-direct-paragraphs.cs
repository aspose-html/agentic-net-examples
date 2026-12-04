// Extract direct child paragraph text from ".content > p" using document.QuerySelectorAll('.content > p') and save to direct_paragraphs.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><div class='content'><p>First paragraph.</p><p>Second paragraph.</p></div><div class='content'><p>Third paragraph.</p></div></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll(".content > p");
            List<string> lines = new List<string>();

            for (int i = 0; i < nodeList.Length; i++)
            {
                Aspose.Html.Dom.Node node = nodeList[i];
                Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    lines.Add(element.TextContent);
                }
            }

            string outputPath = "direct_paragraphs.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Extracted {lines.Count} paragraphs to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}