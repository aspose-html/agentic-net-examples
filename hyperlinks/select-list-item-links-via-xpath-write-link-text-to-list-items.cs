// Select list item links via XPath and write each link's text to list_items.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"
                <html>
                    <body>
                        <ul>
                            <li><a href='link1.html'>First Link</a></li>
                            <li><a href='link2.html'>Second Link</a></li>
                            <li><a href='link3.html'>Third Link</a></li>
                        </ul>
                    </body>
                </html>";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                IXPathResult result = document.Evaluate(
                    "//li//a",
                    document,
                    null,
                    Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                    null);

                List<string> linkTexts = new List<string>();
                Node node;
                while ((node = result.IterateNext()) != null)
                {
                    string text = node.TextContent != null ? node.TextContent.Trim() : string.Empty;
                    if (!string.IsNullOrEmpty(text))
                    {
                        linkTexts.Add(text);
                    }
                }

                File.WriteAllLines("list_items.txt", linkTexts);
                Console.WriteLine("Link texts have been written to list_items.txt");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}