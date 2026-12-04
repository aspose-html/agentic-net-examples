// Extract all email addresses from a webpage by selecting anchor tags with href containing "mailto:".

using System;

class Program
{
    static void Main()
    {
        try
        {
            // URL of the webpage to process
            string url = "https://example.com";

            // Load the HTML document from the URL
            var document = new Aspose.Html.HTMLDocument(url);

            // Select all anchor elements with an href attribute
            Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("a[href]");

            foreach (Aspose.Html.Dom.Node node in nodes)
            {
                if (node is Aspose.Html.HTMLElement element)
                {
                    string href = element.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href) && href.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
                    {
                        string email = href.Substring("mailto:".Length);
                        Console.WriteLine(email);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}