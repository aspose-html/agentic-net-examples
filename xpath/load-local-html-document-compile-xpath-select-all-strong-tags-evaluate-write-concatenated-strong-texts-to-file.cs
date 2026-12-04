// Load a local HTML document, compile an XPath selecting all strong tags, evaluate it, and write the concatenated strong texts to a file.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "strong_texts.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><p>First <strong>Strong1</strong> text.</p><div><strong>Strong2</strong></div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Compile and evaluate XPath to select all <strong> elements
            IXPathResult xpathResult = (IXPathResult)document.Evaluate(
                "//strong",
                document,
                null,
                XPathResultType.UnorderedNodeIterator,
                null);

            // Concatenate the text content of each <strong> element
            StringBuilder sb = new StringBuilder();
            Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                Element element = node as Element;
                if (element != null)
                {
                    sb.Append(element.TextContent);
                }
            }

            // Write the concatenated text to the output file
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine("Strong texts have been written to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}