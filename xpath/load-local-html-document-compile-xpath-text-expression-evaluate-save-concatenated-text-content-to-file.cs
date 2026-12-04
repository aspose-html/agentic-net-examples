// Load a local HTML document, compile an XPath expression '//text()' with CreateExpression, evaluate it, and save the concatenated text content to a file.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, <b>World</b>!</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Compile the XPath expression
                IXPathExpression expression = document.CreateExpression("//text()", null);

                // Evaluate the expression to get an iterator over text nodes
                IXPathResult result = expression.Evaluate(document, Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator, null);

                // Concatenate the text content of all matched nodes
                StringBuilder sb = new StringBuilder();
                Node node;
                while ((node = result.IterateNext()) != null)
                {
                    sb.Append(node.NodeValue);
                }

                // Save the concatenated text to a file
                File.WriteAllText(outputPath, sb.ToString());
            }

            Console.WriteLine("Text content extracted and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}