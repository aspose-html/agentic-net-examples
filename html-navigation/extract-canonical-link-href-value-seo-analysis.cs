// Extract the canonical link element href value for SEO analysis from the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><link rel=\"canonical\" href=\"https://example.com/page\" /></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");
            string canonicalHref = null;

            for (int i = 0; i < links.Length; i++)
            {
                var link = links[i] as Aspose.Html.Dom.Element;
                if (link != null)
                {
                    string rel = link.GetAttribute("rel");
                    if (!string.IsNullOrEmpty(rel) && rel.Equals("canonical", StringComparison.OrdinalIgnoreCase))
                    {
                        canonicalHref = link.GetAttribute("href");
                        break;
                    }
                }
            }

            if (!string.IsNullOrEmpty(canonicalHref))
                Console.WriteLine("Canonical href: " + canonicalHref);
            else
                Console.WriteLine("Canonical link not found.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}