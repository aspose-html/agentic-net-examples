// Implement custom OnlyImageFilter inheriting NodeFilter, create a TreeWalker, add missing alt attributes, and save.

using System;

class OnlyImageFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        return n.LocalName == "img"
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
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                 "<h1>Images without alt</h1>" +
                                 "<img src=\"image1.png\">" +
                                 "<p>Some text.</p>" +
                                 "<img src=\"image2.jpg\" alt=\"Existing alt\">" +
                                 "<img src=\"image3.gif\">" +
                                 "</body></html>";

            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var walker = document.CreateTreeWalker(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ALL,
                new OnlyImageFilter());

            while (walker.NextNode() != null)
            {
                var image = walker.CurrentNode as Aspose.Html.HTMLImageElement;
                if (image != null)
                {
                    string alt = image.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        image.SetAttribute("alt", "auto-generated");
                    }
                }
            }

            document.Save("output.html");
            Console.WriteLine("Processing completed. Output saved to output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}