// Extract blockquote text using document.QuerySelectorAll('blockquote') and save the result to blockquotes.txt.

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
            // Sample HTML content with blockquote elements
            string htmlContent = "<html><body>" +
                                 "<blockquote>First quote</blockquote>" +
                                 "<p>Some paragraph</p>" +
                                 "<blockquote>Second quote</blockquote>" +
                                 "</body></html>";

            // Load HTML from string
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Select all blockquote elements
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("blockquote");

            // Collect blockquote texts
            List<string> blockquoteTexts = new List<string>();
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                string text = element.TextContent?.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    blockquoteTexts.Add(text);
                }
            }

            // Save the extracted texts to a file
            File.WriteAllLines("blockquotes.txt", blockquoteTexts);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}