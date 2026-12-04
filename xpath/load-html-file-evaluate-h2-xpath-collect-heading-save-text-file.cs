// Load an HTML file, evaluate "//section//h2" XPath, collect heading text, and save to a text file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "headings.txt";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<section><h2>First Heading</h2><p>Some text.</p></section>" +
                                    "<section><h2>Second Heading</h2></section>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select all <h2> elements inside <section>
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                "//section//h2",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Collect heading texts
            var headings = new System.Collections.Generic.List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                headings.Add(node.TextContent);
            }

            // Save headings to a text file
            System.IO.File.WriteAllLines(outputPath, headings);
            Console.WriteLine("Headings extracted and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}