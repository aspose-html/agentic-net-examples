// Load a local HTML document, create a NodeIterator for the body, iterate and count element nodes, and write the count to a summary file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "summary.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><div>Test</div><p>Paragraph</p></body></html>");
            }

            // Load the local HTML document
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Create a NodeIterator for the body element
            INodeIterator iterator = doc.CreateNodeIterator(doc.Body);

            // Iterate and count element nodes
            int elementCount = 0;
            Node node;
            while ((node = iterator.NextNode()) != null)
            {
                if (node.NodeType == Node.ELEMENT_NODE)
                {
                    elementCount++;
                }
            }

            // Write the count to a summary file
            File.WriteAllText(outputPath, elementCount.ToString());

            Console.WriteLine($"Element nodes count: {elementCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}