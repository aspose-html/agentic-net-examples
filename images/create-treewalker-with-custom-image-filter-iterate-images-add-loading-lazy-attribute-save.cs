// Create a TreeWalker with custom OnlyImageFilter, iterate images, add loading='lazy' attribute, and save.

using System;

class OnlyImageFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        return string.Equals("img", n.LocalName, StringComparison.OrdinalIgnoreCase)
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
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><img src='image1.png'><p>Text</p><img src='image2.jpg'></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var walker = document.CreateTreeWalker(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ALL,
                new OnlyImageFilter());

            while (walker.NextNode() != null)
            {
                var image = (Aspose.Html.HTMLImageElement)walker.CurrentNode;
                image.SetAttribute("loading", "lazy");
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}