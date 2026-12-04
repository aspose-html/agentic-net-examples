// Extract text from ".footer-links a" elements using document.QuerySelectorAll('.footer-links a') and save to footer_links_list.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><div class='footer-links'><a href='link1.html'>Link One</a><a href='link2.html'>Link Two</a></div></body></html>";

            // Load HTML from string (use two-argument constructor)
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Select all anchor elements inside .footer-links
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".footer-links a");

            // Collect text contents
            List<string> lines = new List<string>();
            foreach (Node node in elements)
            {
                HTMLElement element = node as HTMLElement;
                if (element != null)
                {
                    string text = element.TextContent != null ? element.TextContent.Trim() : string.Empty;
                    if (!string.IsNullOrEmpty(text))
                    {
                        lines.Add(text);
                    }
                }
            }

            // Save to file
            string outputPath = "footer_links_list.txt";
            File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"Extracted {lines.Count} link(s) and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}