// Apply a custom NodeFilter that excludes nodes with display:none style during DOM traversal.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body>" +
                          "<div style='display:none'>Hidden</div>" +
                          "<p>Visible paragraph</p>" +
                          "<span style='color:red'>Red text</span>" +
                          "</body></html>";

            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            var iterator = document.CreateNodeIterator(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                new OnlyDisplayNoneFilter());

            Aspose.Html.Dom.Node node;
            while ((node = iterator.NextNode()) != null)
            {
                Console.WriteLine(node.NodeName);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

class OnlyDisplayNoneFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        var element = n as Aspose.Html.Dom.Element;
        if (element != null)
        {
            string style = element.GetAttribute("style");
            if (!string.IsNullOrEmpty(style) && style.Contains("display:none"))
            {
                return FILTER_SKIP;
            }
        }
        return FILTER_ACCEPT;
    }
}