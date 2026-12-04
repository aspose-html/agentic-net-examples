// Use NodeIterator to traverse text nodes, replace multiple spaces with single space, and save.

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><p>Some   text   with   multiple   spaces.</p></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                Aspose.Html.Dom.Traversal.INodeIterator iterator = document.CreateNodeIterator(
                    document.Body,
                    Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_TEXT,
                    null);

                Aspose.Html.Dom.Node node;
                while ((node = iterator.NextNode()) != null)
                {
                    string text = node.TextContent;
                    string replaced = Regex.Replace(text, @"\s+", " ");
                    if (text != replaced)
                    {
                        node.TextContent = replaced;
                    }
                }

                string outputPath = "output.html";
                document.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}