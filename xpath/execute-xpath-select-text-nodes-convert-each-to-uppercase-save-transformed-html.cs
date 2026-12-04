// Execute XPath to select text nodes, convert each to uppercase, and save the transformed HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>Hello <span>world</span>! This is a test.</p></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Evaluate XPath to select all text nodes
            var result = document.Evaluate(
                "//text()",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Iterate over each text node and convert its value to uppercase
            Aspose.Html.Dom.Node node = result.IterateNext();
            while (node != null)
            {
                if (node.NodeValue != null)
                {
                    node.NodeValue = node.NodeValue.ToUpperInvariant();
                }
                node = result.IterateNext();
            }

            // Save the transformed HTML to a file
            string outputPath = System.IO.Path.Combine(
                System.IO.Directory.GetCurrentDirectory(),
                "transformed.html");
            document.Save(outputPath);

            Console.WriteLine("Transformed HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}