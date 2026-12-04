// Assign sequential ids to h2 headings missing ids via XPath and save updated HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "updated.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
@"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h2>First heading</h2>
<h2 id=""existing"">Second heading</h2>
<h2>Third heading</h2>
</body>
</html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select <h2> elements without an id attribute
            var xpathResult = document.Evaluate(
                "//h2[not(@id)]",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            int counter = 1;
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                var element = (Aspose.Html.HTMLElement)node;
                element.SetAttribute("id", $"h2-{counter}");
                counter++;
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Updated HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}