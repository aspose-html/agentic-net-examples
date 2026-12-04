// Create TreeWalker with custom filter for styled elements, clear their style attributes, and save.

using System;

class StyledElementFilter : Aspose.Html.Dom.Traversal.INodeFilter
{
    public short AcceptNode(Aspose.Html.Dom.Node node)
    {
        if (node.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
        {
            var element = (Aspose.Html.Dom.Element)node;
            if (element.HasAttribute("style"))
                return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT;
        }
        return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_SKIP;
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><head><title>Test</title></head><body><div style=\"color:red;\">Hello</div><p>No style</p><span style=\"font-weight:bold;\">World</span></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var filter = new StyledElementFilter();
            var walker = document.CreateTreeWalker(
                document.Body,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                filter);

            Aspose.Html.Dom.Node current = walker.CurrentNode;
            while (current != null)
            {
                var element = (Aspose.Html.Dom.Element)current;
                element.RemoveAttribute("style");
                current = walker.NextNode();
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}