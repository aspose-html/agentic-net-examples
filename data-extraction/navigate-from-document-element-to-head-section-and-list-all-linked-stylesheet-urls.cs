// Navigate from the document element to the head section and list all linked stylesheet URLs.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with stylesheet links
            string htmlContent = "<!DOCTYPE html><html><head>" +
                                 "<link rel=\"stylesheet\" href=\"style1.css\">" +
                                 "<link rel=\"stylesheet\" href=\"style2.css\">" +
                                 "<link rel=\"icon\" href=\"favicon.ico\">" +
                                 "</head><body><p>Hello World</p></body></html>";

            // Load the document (use two‑argument constructor for inline HTML)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the <html> element (document element)
            Aspose.Html.Dom.Element htmlElement = document.DocumentElement;

            // Navigate to the <head> element
            Aspose.Html.Dom.Element headElement = null;
            Aspose.Html.Dom.Node child = htmlElement.FirstChild;
            while (child != null)
            {
                if (child.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                {
                    Aspose.Html.Dom.Element elem = (Aspose.Html.Dom.Element)child;
                    if (string.Equals(elem.TagName, "head", StringComparison.OrdinalIgnoreCase))
                    {
                        headElement = elem;
                        break;
                    }
                }
                child = child.NextSibling;
            }

            if (headElement == null)
            {
                Console.WriteLine("Head element not found.");
                return;
            }

            // List all linked stylesheet URLs in the head
            Aspose.Html.Collections.HTMLCollection linkElements = headElement.GetElementsByTagName("link");
            foreach (Aspose.Html.Dom.Element link in linkElements)
            {
                string rel = link.GetAttribute("rel");
                if (!string.IsNullOrEmpty(rel) && rel.Equals("stylesheet", StringComparison.OrdinalIgnoreCase))
                {
                    string href = link.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                    {
                        // Resolve relative URLs against the document's base URI
                        Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);
                        Console.WriteLine(resolvedUrl.Href);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}