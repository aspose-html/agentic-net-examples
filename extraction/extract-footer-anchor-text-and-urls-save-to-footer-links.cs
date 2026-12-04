// Extract footer anchor text and URLs using document.QuerySelectorAll('footer a[href]'), reading TextContent and href, and save to footer_links.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><footer><a href=\"https://example.com/page1\">Link1</a><a href=\"https://example.com/page2\">Link2</a></footer></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("footer a[href]");
                var lines = new System.Collections.Generic.List<string>();
                foreach (Aspose.Html.Dom.Element element in nodes)
                {
                    string href = element.GetAttribute("href");
                    string text = element.TextContent != null ? element.TextContent.Trim() : string.Empty;
                    if (!string.IsNullOrEmpty(href))
                    {
                        lines.Add($"{text}\t{href}");
                    }
                }
                System.IO.File.WriteAllLines("footer_links.txt", lines);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}