// Load an HTML document from a remote URL and extract all hyperlink URLs with a CSS selector.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load HTML document from a remote URL
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://example.com");

            // Select all anchor elements with an href attribute using a CSS selector
            Aspose.Html.Collections.NodeList linkNodes = document.QuerySelectorAll("a[href]");

            for (int i = 0; i < linkNodes.Length; i++)
            {
                Aspose.Html.Dom.Element linkElement = linkNodes[i] as Aspose.Html.Dom.Element;
                if (linkElement != null)
                {
                    string href = linkElement.GetAttribute("href");
                    // Resolve relative URLs against the document's base URI
                    Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);
                    Console.WriteLine(resolvedUrl.Href);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}