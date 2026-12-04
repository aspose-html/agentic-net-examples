// Create a TreeWalker with filter for elements having data-toggle, set attribute to 'collapse', and save.

using System;

class DataToggleFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        if (n.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
        {
            var element = (Aspose.Html.HTMLElement)n;
            if (element.HasAttribute("data-toggle"))
                return FILTER_ACCEPT;
        }
        return FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><title>Test</title></head><body><div data-toggle=\"expand\">Item 1</div><p>No toggle</p><span data-toggle=\"open\">Item 2</span></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var walker = document.CreateTreeWalker(document, Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT, new DataToggleFilter());
            while (walker.NextNode() != null)
            {
                var element = (Aspose.Html.HTMLElement)walker.CurrentNode;
                element.SetAttribute("data-toggle", "collapse");
            }
            document.Save("output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}