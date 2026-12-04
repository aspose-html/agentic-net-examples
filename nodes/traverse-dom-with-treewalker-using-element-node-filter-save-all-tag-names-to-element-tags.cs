// Traverse DOM with TreeWalker using element-node filter and save all tag names to element_tags.txt.

using System;
using System.Collections.Generic;
using System.IO;

public class OnlyElementFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node node)
    {
        if (node.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
            return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT;
        return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_SKIP;
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div><p>Hello</p><span>World</span></div></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            var walker = document.CreateTreeWalker(
                document.DocumentElement,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ALL,
                new OnlyElementFilter());

            var tags = new List<string>();

            while (walker.NextNode() != null)
            {
                var node = walker.CurrentNode;
                if (node != null)
                {
                    tags.Add(node.NodeName);
                }
            }

            string outputPath = "element_tags.txt";
            File.WriteAllLines(outputPath, tags);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}