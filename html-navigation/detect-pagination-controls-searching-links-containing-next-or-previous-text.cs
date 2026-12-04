// Detect pagination controls by searching for links containing “next” or “previous” text.

using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"
                <html>
                <body>
                    <a href='page1.html'>Previous</a>
                    <a href='page2.html'>Next</a>
                    <a href='page3.html'>Home</a>
                </body>
                </html>";

            // Load document from string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                var paginationLinks = new List<Dictionary<string, string>>();
                Aspose.Html.Collections.HTMLCollection links = document.Links;
                for (int i = 0; i < links.Length; i++)
                {
                    Aspose.Html.Dom.Element link = links[i];
                    string href = link.GetAttribute("href");
                    if (string.IsNullOrEmpty(href))
                        continue;

                    string text = link.TextContent != null ? link.TextContent.Trim() : string.Empty;
                    if (text.IndexOf("next", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("previous", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        var item = new Dictionary<string, string>
                        {
                            { "href", href },
                            { "text", text }
                        };
                        paginationLinks.Add(item);
                    }
                }

                Console.WriteLine("Detected pagination links:");
                foreach (var item in paginationLinks)
                {
                    Console.WriteLine($"Text: {item["text"]}, Href: {item["href"]}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}