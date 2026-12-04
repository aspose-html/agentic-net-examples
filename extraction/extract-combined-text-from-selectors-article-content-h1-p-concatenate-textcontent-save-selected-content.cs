// Extract combined text from selectors "article.content h1, article.content p" using document.QuerySelectorAll, concatenate TextContent, and save to selected_content.txt.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<article class='content'><h1>Title</h1><p>Paragraph 1.</p><p>Paragraph 2.</p></article>";
            HTMLDocument document = new HTMLDocument(html, "about:blank");
            Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("article.content h1, article.content p");
            StringBuilder sb = new StringBuilder();
            foreach (Node node in nodes)
            {
                sb.Append(node.TextContent);
                sb.Append(" ");
            }
            string combined = sb.ToString().Trim();
            File.WriteAllText("selected_content.txt", combined);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}