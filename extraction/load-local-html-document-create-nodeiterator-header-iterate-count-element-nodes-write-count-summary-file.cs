// Load a local HTML document, create a NodeIterator for the header, iterate and count element nodes, and write the count to a summary file.

using System;
using System.IO;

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><header><h1>Title</h1><nav><a href=\"#\">Link</a></nav></header><section><p>Paragraph</p></section></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Locate the first <header> element
            var headers = doc.GetElementsByTagName("header");
            if (headers.Length == 0)
                throw new Exception("No <header> element found in the document.");

            var header = (Aspose.Html.HTMLElement)headers[0];

            // Create a NodeIterator starting at the header element
            var iterator = doc.CreateNodeIterator(header);

            // Iterate and count element nodes
            int elementCount = 0;
            Aspose.Html.Dom.Node node;
            while ((node = iterator.NextNode()) != null)
            {
                if (node.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                {
                    elementCount++;
                }
            }

            // Write the count to a summary file
            File.WriteAllText(outputPath, $"Header element node count: {elementCount}");
            Console.WriteLine($"Count written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}