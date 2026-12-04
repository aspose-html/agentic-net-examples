// Create a TreeWalker with custom OnlyImageFilter, locate the first image, change its src attribute, then save.

using System;

class OnlyImageFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        return string.Equals("img", n.LocalName) ? Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT : Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_SKIP;
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><body><img src='old.png'/></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var iterator = document.CreateTreeWalker(document, Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ALL, new OnlyImageFilter());

            while (iterator.NextNode() != null)
            {
                var image = (Aspose.Html.HTMLImageElement)iterator.CurrentNode;
                image.Src = "new.png";
                break;
            }

            document.Save("output.html");
            System.Console.WriteLine("Document saved to output.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}