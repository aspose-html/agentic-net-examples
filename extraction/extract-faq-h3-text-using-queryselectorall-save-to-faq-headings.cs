// Extract text from ".faq h3" elements using document.QuerySelectorAll('.faq h3') and save to faq_headings.txt.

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
            string htmlContent = "<html><body><div class='faq'><h3>Question 1</h3><p>Answer 1</p><h3>Question 2</h3><p>Answer 2</p></div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".faq h3");
            var lines = new List<string>();
            foreach (HTMLElement element in elements)
            {
                lines.Add(element.TextContent);
            }
            string outputPath = "faq_headings.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Extracted {lines.Count} headings to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}