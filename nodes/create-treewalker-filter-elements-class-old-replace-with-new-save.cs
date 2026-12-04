// Create a TreeWalker with filter for elements having class 'old', replace class with 'new', and save.

using System;

class OldClassFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        if (n.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
        {
            var el = (Aspose.Html.HTMLElement)n;
            var classAttr = el.GetAttribute("class");
            if (classAttr == "old")
            {
                return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT;
            }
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
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div class='old'>Old content</div><p class='old'>Another old</p><span>No change</span></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var walker = document.CreateTreeWalker(document.DocumentElement, Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT, new OldClassFilter());

            while (walker.NextNode() != null)
            {
                var element = (Aspose.Html.HTMLElement)walker.CurrentNode;
                element.SetAttribute("class", "new");
            }

            document.Save(outputPath);
            System.Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}