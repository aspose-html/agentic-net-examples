// Use XPath to find span elements containing 'important', wrap them in strong tags, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p>Some <span>important</span> text and another <span>not important</span> and <span>very important</span>.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var xpathResult = document.Evaluate(
                "//span[contains(., 'important')]",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            Aspose.Html.Dom.Node node = xpathResult.IterateNext();
            while (node != null)
            {
                var span = node as Aspose.Html.HTMLElement;
                if (span != null)
                {
                    var parent = span.ParentNode;
                    var strong = (Aspose.Html.HTMLElement)document.CreateElement("strong");
                    parent.ReplaceChild(strong, span);
                    strong.AppendChild(span);
                }
                node = xpathResult.IterateNext();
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