// Extract anchor text and URLs via document.QuerySelectorAll('a[href]'), reading TextContent and GetAttribute('href'), and save to links.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body>" +
                                 "<a href=\"https://example.com\">Example Site</a>" +
                                 "<a href=\"page2.html\">Page Two</a>" +
                                 "</body></html>";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("a[href]");

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter("links.txt"))
                {
                    for (int i = 0; i < nodeList.Length; i++)
                    {
                        Aspose.Html.HTMLElement link = nodeList[i] as Aspose.Html.HTMLElement;
                        if (link != null)
                        {
                            string href = link.GetAttribute("href");
                            string text = link.TextContent != null ? link.TextContent.Trim() : string.Empty;

                            if (!string.IsNullOrEmpty(href))
                            {
                                writer.WriteLine($"{text}\t{href}");
                            }
                        }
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