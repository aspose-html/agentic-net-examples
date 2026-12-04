// Extract text from ".reviews blockquote" elements using document.QuerySelectorAll('.reviews blockquote') and save to review_quotes.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><body><div class='reviews'><blockquote>First quote</blockquote><blockquote>Second quote</blockquote></div></body></html>";
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".reviews blockquote");
            List<string> lines = new List<string>();

            foreach (HTMLElement element in elements)
            {
                lines.Add(element.InnerHTML);
            }

            string outputPath = "review_quotes.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Extracted {lines.Count} quotes to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}