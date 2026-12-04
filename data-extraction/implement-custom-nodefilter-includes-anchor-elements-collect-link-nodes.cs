// Implement a custom NodeFilter that includes only anchor elements and use it to collect link nodes.

using System;
using System.Collections.Generic;

class OnlyAnchorFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        if (n is Aspose.Html.Dom.Element e && string.Equals("a", e.LocalName, StringComparison.OrdinalIgnoreCase))
            return FILTER_ACCEPT;
        return FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body>" +
                          "<a href='https://example.com'>Example</a>" +
                          "<p>Paragraph</p>" +
                          "<a href='https://test.com'>Test</a>" +
                          "</body></html>";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                var filter = new OnlyAnchorFilter();

                Aspose.Html.Dom.Traversal.ITreeWalker walker = document.CreateTreeWalker(
                    document,
                    Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                    filter);

                List<Aspose.Html.Dom.Element> links = new List<Aspose.Html.Dom.Element>();

                while (walker.NextNode() != null)
                {
                    Aspose.Html.Dom.Element element = walker.CurrentNode as Aspose.Html.Dom.Element;
                    if (element != null)
                    {
                        links.Add(element);
                    }
                }

                foreach (Aspose.Html.Dom.Element link in links)
                {
                    string href = link.GetAttribute("href");
                    string text = link.TextContent != null ? link.TextContent.Trim() : string.Empty;
                    Console.WriteLine($"Href: {href}, Text: {text}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}