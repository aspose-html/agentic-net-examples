// Use NodeIterator to iterate text nodes, trim whitespace, and write cleaned HTML to output.html.

using System;

class TextNodeFilter : Aspose.Html.Dom.Traversal.INodeFilter
{
    public short AcceptNode(Aspose.Html.Dom.Node n)
    {
        return n.NodeType == Aspose.Html.Dom.Node.TEXT_NODE
            ? Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT
            : Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p>   Hello   world!   </p><div>   Sample   text   </div></body></html>";
            string baseUri = "about:blank";
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            var iterator = document.CreateNodeIterator(
                document.Body,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_TEXT,
                new TextNodeFilter());

            Aspose.Html.Dom.Node node;
            while ((node = iterator.NextNode()) != null)
            {
                string trimmed = node.TextContent.Trim();
                node.TextContent = trimmed;
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine("Cleaned HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}