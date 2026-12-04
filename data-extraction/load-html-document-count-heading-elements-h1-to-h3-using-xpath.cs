// Load an HTML document and count the number of heading elements from h1 to h3 using XPath.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = "<html><body>" +
                          "<h1>Title</h1>" +
                          "<h2>Subtitle</h2>" +
                          "<h3>Section</h3>" +
                          "<h4>Ignore</h4>" +
                          "</body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Evaluate XPath to select h1, h2, h3 elements
            var xpathResult = document.Evaluate(
                "//h1 | //h2 | //h3",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            int headingCount = 0;
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                headingCount++;
            }

            Console.WriteLine($"Number of heading elements (h1-h3): {headingCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}