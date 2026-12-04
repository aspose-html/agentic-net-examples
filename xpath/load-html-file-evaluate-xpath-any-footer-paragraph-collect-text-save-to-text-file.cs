// Load an HTML file, evaluate XPathResultType.Any expression "//footer//p" XPath, collect text, and save to a text file.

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
            string outputPath = "footer_text.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><footer><p>First paragraph.</p><div><p>Second paragraph.</p></div></footer></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Evaluate XPath to select all <p> elements inside <footer>
            IXPathResult result = document.Evaluate("//footer//p", document, null, XPathResultType.Any, null);

            // Collect text content from each selected node
            StringBuilder sb = new StringBuilder();
            Node node;
            while ((node = result.IterateNext()) != null)
            {
                sb.AppendLine(node.TextContent);
            }

            // Save the collected text to a file
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine("Extracted text saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}