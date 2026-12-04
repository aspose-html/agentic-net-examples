// Locate elements matching an XPath expression and replace their outer HTML with a custom snippet.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div class='target'>Old</div><p>Other</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            string xpathExpression = "//div[@class='target']";
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                xpathExpression,
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.OuterHTML = "<span>New Content</span>";
                }
            }

            document.Save("output.html");
            System.Console.WriteLine("Elements replaced and saved to output.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}