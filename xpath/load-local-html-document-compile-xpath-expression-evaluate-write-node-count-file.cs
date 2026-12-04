// Load a local HTML document, compile an XPath expression '//a' with CreateExpression, evaluate it, and write the count of resulting nodes to a file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "result.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <a href=""https://example.com"">Link 1</a>
    <p>Paragraph</p>
    <a href=""https://example.org"">Link 2</a>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Compile the XPath expression
            Aspose.Html.Dom.XPath.IXPathExpression expression = document.CreateExpression("//a", null);

            // Evaluate the expression
            Aspose.Html.Dom.XPath.IXPathResult result = expression.Evaluate(document, Aspose.Html.Dom.XPath.XPathResultType.Any, null);

            // Count the resulting nodes
            int nodeCount = 0;
            for (Aspose.Html.Dom.Node node; (node = result.IterateNext()) != null;)
            {
                nodeCount++;
            }

            // Write the count to a file
            File.WriteAllText(outputPath, nodeCount.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}