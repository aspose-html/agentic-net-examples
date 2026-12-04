// Use XPath to select paragraph nodes containing the word "example" and highlight them.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"
                <html>
                    <head><title>Sample</title></head>
                    <body>
                        <p>This is an example paragraph.</p>
                        <p>This paragraph does not contain the keyword.</p>
                        <p>Another example here.</p>
                    </body>
                </html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // XPath to select <p> elements containing the word "example"
            string xpath = "//p[contains(., 'example')]";

            // Evaluate XPath expression
            Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                xpath,
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Iterate over matching nodes and highlight them
            Aspose.Html.Dom.Node node = result.IterateNext();
            while (node != null)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.SetAttribute("style", "background-color:yellow;");
                }
                node = result.IterateNext();
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}