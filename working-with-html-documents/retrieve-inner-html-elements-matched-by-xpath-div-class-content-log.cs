// Retrieve inner HTML of elements matched by XPath "//div[@class='content']" and log it.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><body><div class='content'><p>Hello</p></div><div class='content'>World</div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var xpathResult = document.Evaluate(
                "//div[@class='content']",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.OrderedNodeIterator,
                null);

            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    System.Console.WriteLine(element.InnerHTML);
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}