// Extract link text from "ul > li > a" using document.QuerySelectorAll('ul > li > a') and save to list_links.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><ul><li><a href='link1.html'>Link One</a></li><li><a href='link2.html'>Link Two</a></li></ul></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("ul > li > a");
                var lines = new System.Collections.Generic.List<string>();
                for (int i = 0; i < nodes.Length; i++)
                {
                    Aspose.Html.Dom.Element element = nodes[i] as Aspose.Html.Dom.Element;
                    if (element != null)
                    {
                        string text = element.TextContent != null ? element.TextContent.Trim() : string.Empty;
                        lines.Add(text);
                    }
                }
                System.IO.File.WriteAllLines("list_links.txt", lines);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}