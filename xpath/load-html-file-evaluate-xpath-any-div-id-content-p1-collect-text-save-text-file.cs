// Load an HTML file, evaluate XPathResultType.Any expression "//div[@id='content']//p[1]" XPath, collect text, and save to a text file.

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
            string outputPath = "output.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id='content'><p>First paragraph text.</p><p>Second paragraph.</p></div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate the XPath expression
            string xpath = "//div[@id='content']//p[1]";
            IXPathResult result = document.Evaluate(xpath, document, null, Aspose.Html.Dom.XPath.XPathResultType.Any, null);

            // Collect text from the resulting nodes
            StringBuilder sb = new StringBuilder();
            Node node = result.IterateNext();
            while (node != null)
            {
                sb.AppendLine(node.TextContent);
                node = result.IterateNext();
            }

            // Save the collected text to a file
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine("XPath extraction completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}