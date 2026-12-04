// Apply a custom NodeFilter that includes only nodes whose inner HTML length exceeds 200 characters.

using System;

class OnlyLongContentFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        if (n is Aspose.Html.HTMLElement element && element.InnerHTML != null && element.InnerHTML.Length > 200)
        {
            return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT;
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
            string html = "<html><body>" +
                          "<div>" + new string('a', 250) + "</div>" +
                          "<p>Short paragraph.</p>" +
                          "<section>" + new string('b', 150) + "</section>" +
                          "</body></html>";

            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            Aspose.Html.Dom.Traversal.ITreeWalker walker = document.CreateTreeWalker(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ALL,
                new OnlyLongContentFilter()
            );

            while (walker.NextNode() != null)
            {
                Aspose.Html.Dom.Node current = walker.CurrentNode;
                if (current is Aspose.Html.HTMLElement element)
                {
                    System.Console.WriteLine("Node InnerHTML length: " + element.InnerHTML.Length);
                    System.Console.WriteLine(element.InnerHTML);
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}