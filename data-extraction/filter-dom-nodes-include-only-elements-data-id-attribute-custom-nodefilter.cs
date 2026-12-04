// Filter DOM nodes to include only elements with a data-id attribute using a custom NodeFilter.

using System;
using Aspose.Html;

class OnlyDataIdFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        if (n.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
        {
            var element = (Aspose.Html.Dom.Element)n;
            var attr = element.GetAttribute("data-id");
            if (!string.IsNullOrEmpty(attr))
            {
                return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT;
            }
        }
        return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string html = @"
                <html>
                    <body>
                        <div data-id='123'>First</div>
                        <p>No data-id here</p>
                        <span data-id='abc'>Second</span>
                        <section><article data-id='456'>Nested</article></section>
                    </body>
                </html>";
            // Load HTML content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Create a TreeWalker with the custom filter
            Aspose.Html.Dom.Traversal.ITreeWalker walker = document.CreateTreeWalker(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ALL,
                new OnlyDataIdFilter()
            );

            // Iterate and output elements that have data-id attribute
            while (walker.NextNode() != null)
            {
                var current = walker.CurrentNode;
                if (current != null && current.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                {
                    var element = (Aspose.Html.Dom.Element)current;
                    Console.WriteLine(element.OuterHTML);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}