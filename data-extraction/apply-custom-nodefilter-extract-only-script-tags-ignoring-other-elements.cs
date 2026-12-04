// Apply a custom NodeFilter to extract only script tags while ignoring other elements.

using System;

class OnlyScriptFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        return string.Equals("script", n.LocalName, System.StringComparison.OrdinalIgnoreCase) ? FILTER_ACCEPT : FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><head><script src='a.js'></script></head><body><script>console.log('test');</script><div>Not script</div></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            Aspose.Html.Dom.Traversal.ITreeWalker walker = document.CreateTreeWalker(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                new OnlyScriptFilter()
            );

            while (walker.NextNode() != null)
            {
                Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)walker.CurrentNode;
                System.Console.WriteLine(element.OuterHTML);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}