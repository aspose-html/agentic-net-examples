// Build a NodeIterator with a filter for href attributes, collect href values, and write to hrefs.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class HrefFilter : NodeFilter
{
    public override short AcceptNode(Node n)
    {
        var element = n as Element;
        if (element != null && element.HasAttribute("href"))
        {
            return NodeFilter.FILTER_ACCEPT;
        }
        return NodeFilter.FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"
                <html>
                    <body>
                        <a href='https://example.com/page1'>Link 1</a>
                        <a href='https://example.com/page2'>Link 2</a>
                        <div>
                            <a href='https://example.com/page3'>Link 3</a>
                        </div>
                        <p>No link here</p>
                    </body>
                </html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var iterator = document.CreateNodeIterator(
                document,
                NodeFilter.SHOW_ELEMENT,
                new HrefFilter());

            var hrefs = new List<string>();
            Node node;
            while ((node = iterator.NextNode()) != null)
            {
                var element = node as Element;
                if (element != null)
                {
                    string href = element.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                    {
                        hrefs.Add(href);
                    }
                }
            }

            File.WriteAllLines("hrefs.txt", hrefs);
            Console.WriteLine("Collected {0} href(s) and saved to hrefs.txt.", hrefs.Count);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}