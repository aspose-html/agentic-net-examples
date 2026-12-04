// Load a local HTML file and retrieve the page title using an XPath expression.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample Title</title></head><body><p>Hello</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var doc = new Aspose.Html.HTMLDocument(inputPath);

            string xpath = "//title";
            Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate(
                xpath,
                doc,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.FirstOrderedNode,
                null);

            Aspose.Html.Dom.Node node = result.SingleNodeValue;
            if (node != null)
            {
                var element = node as Aspose.Html.Dom.Element;
                string title = element != null ? element.TextContent : string.Empty;
                Console.WriteLine("Page title: " + title);
            }
            else
            {
                Console.WriteLine("Title element not found.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}