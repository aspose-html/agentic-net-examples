// Run XPath to select table rows, assign class 'row' to each, and save the HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table>
<tr><td>Cell 1</td></tr>
<tr><td>Cell 2</td></tr>
</table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select all <tr> elements
            IXPathResult xpathResult = document.Evaluate(
                "//tr",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Iterate over the selected nodes and set class attribute
            Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                if (node is Element element)
                {
                    element.SetAttribute("class", "row");
                }
            }

            // Save the modified HTML document
            document.Save(outputPath);

            Console.WriteLine($"HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}