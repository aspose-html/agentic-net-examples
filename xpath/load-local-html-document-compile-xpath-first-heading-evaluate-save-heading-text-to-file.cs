// Load a local HTML document, compile an XPath expression that returns the first heading element, evaluate it, and save the heading's text content to a file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "heading.txt";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1><p>Sample paragraph.</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Compile an XPath expression that selects the first heading element (h1)
            var xpathExpression = document.CreateExpression("//h1[1]", null);

            // Evaluate the expression
            var xpathResult = xpathExpression.Evaluate(document, Aspose.Html.Dom.XPath.XPathResultType.FirstOrderedNode, null);

            // Retrieve the heading element and its text content
            var headingElement = xpathResult.SingleNodeValue as Aspose.Html.Dom.Element;
            string headingText = headingElement != null ? headingElement.TextContent : string.Empty;

            // Save the heading text to a file
            System.IO.File.WriteAllText(outputPath, headingText);

            System.Console.WriteLine("Heading text saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}