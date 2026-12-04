// Create a TreeWalker with ShowAll filter, traverse all nodes, count elements, and write count to count.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><div><p>Hello</p><img src='a.png'/></div></body></html>";
            HTMLDocument document = new HTMLDocument(html, "about:blank");

            ITreeWalker walker = document.CreateTreeWalker(
                document,
                NodeFilter.SHOW_ALL,
                null);

            long elementCount = 0;
            Node node;
            while ((node = walker.NextNode()) != null)
            {
                if (node.NodeType == Node.ELEMENT_NODE)
                {
                    elementCount++;
                }
            }

            File.WriteAllText("count.txt", elementCount.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}