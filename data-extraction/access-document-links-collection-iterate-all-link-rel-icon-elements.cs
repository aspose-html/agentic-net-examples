// Access the document's Links collection to iterate over all <link rel="icon"> elements.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><link rel=\"icon\" href=\"icon.png\"><link rel=\"stylesheet\" href=\"style.css\"></head><body></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                System.Collections.Generic.List<string> iconLinks = new System.Collections.Generic.List<string>();
                foreach (Aspose.Html.Dom.Element linkElement in document.Links)
                {
                    string rel = linkElement.GetAttribute("rel");
                    if (!string.IsNullOrEmpty(rel) && string.Equals(rel, "icon", System.StringComparison.OrdinalIgnoreCase))
                    {
                        string href = linkElement.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href))
                        {
                            iconLinks.Add(href);
                        }
                    }
                }

                Console.WriteLine("Found <link rel=\"icon\"> elements:");
                foreach (string href in iconLinks)
                {
                    Console.WriteLine(href);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}