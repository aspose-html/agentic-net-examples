// Execute XPath to find text nodes containing 'sample', wrap them in mark tags, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>This is a sample text. Another sample here.</p></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // XPath to select text nodes containing the word 'sample'
            string xpath = "//text()[contains(., 'sample')]";

            // Evaluate XPath
            Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                xpath,
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Iterate over matching text nodes and wrap them in <mark> tags
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                // Create <mark> element
                var markElement = document.CreateElement("mark") as Aspose.Html.HTMLElement;
                if (markElement == null) continue;

                // Set the text of the <mark> element
                markElement.InnerHTML = node.NodeValue;

                // Replace the original text node with the <mark> element
                Aspose.Html.Dom.Node parent = node.ParentNode;
                if (parent != null)
                {
                    parent.ReplaceChild(markElement, node);
                }
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}