// Parse an HTML string and collect the text of all paragraph elements using XPath.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>First paragraph.</p><div><p>Second paragraph.</p></div></body></html>";

            // Load HTML from string using two-argument constructor
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Evaluate XPath to select all <p> elements
            Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                "//p",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Iterate over the selected nodes and print their inner HTML
            Aspose.Html.Dom.Node node = result.IterateNext();
            while (node != null)
            {
                if (node is Aspose.Html.HTMLElement element)
                {
                    Console.WriteLine(element.InnerHTML);
                }
                node = result.IterateNext();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}