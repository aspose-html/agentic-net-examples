// Extract all hyperlink URLs from the Markdown document and store them in a list.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string markdown = "# Sample\n[Link1](https://example.com)\nSome text [Link2](http://test.com/page)";
            using (var markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");
                List<string> hyperlinkUrls = new List<string>();
                foreach (Aspose.Html.Dom.Element linkElement in htmlDoc.Links)
                {
                    string href = linkElement.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                    {
                        hyperlinkUrls.Add(href);
                    }
                }
                Console.WriteLine("Extracted URLs:");
                foreach (string url in hyperlinkUrls)
                {
                    Console.WriteLine(url);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}