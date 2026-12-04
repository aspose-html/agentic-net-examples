// Load page.html, evaluate XPath "//*[@class='happy']//span", iterate results, and write each outer HTML to spans.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "spans.html";

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                "//*[@class='happy']//span",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            using (var writer = new System.IO.StreamWriter(outputPath, false))
            {
                Aspose.Html.Dom.Node node;
                while ((node = xpathResult.IterateNext()) != null)
                {
                    if (node.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                    {
                        var element = (Aspose.Html.HTMLElement)node;
                        writer.WriteLine(element.OuterHTML);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}