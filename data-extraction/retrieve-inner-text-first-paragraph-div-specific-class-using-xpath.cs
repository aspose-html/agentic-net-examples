// Retrieve the inner text of the first paragraph inside a div with a specific class using XPath.

using System;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string html = @"<html><body>" +
                          @"<div class='myClass'><p>First paragraph text.</p><p>Second paragraph.</p></div>" +
                          @"<div class='otherClass'><p>Other div paragraph.</p></div>" +
                          @"</body></html>";

            // Load HTML content using the two‑argument constructor (inline content, base URI)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // XPath to select the first <p> inside a <div> with class 'myClass'
            string xpath = "//div[contains(@class,'myClass')]//p[1]";

            // Evaluate the XPath expression
            Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                xpath,
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Retrieve the first matching node
            Aspose.Html.Dom.Node node = result.IterateNext();

            if (node != null && node is Aspose.Html.HTMLElement element)
            {
                // Output the inner text (using InnerHTML for plain text)
                System.Console.WriteLine(element.InnerHTML);
            }
            else
            {
                System.Console.WriteLine("Paragraph not found.");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}