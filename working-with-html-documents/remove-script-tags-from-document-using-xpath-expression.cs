// Remove all <script> tags from the document using an XPath expression.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <script src=""example.js""></script>
</head>
<body>
    <h1>Hello World</h1>
    <script>
        console.log('Test');
    </script>
</body>
</html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select all <script> elements
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                "//script",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Remove each script element
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                if (node.ParentNode != null)
                {
                    node.ParentNode.RemoveChild(node);
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}