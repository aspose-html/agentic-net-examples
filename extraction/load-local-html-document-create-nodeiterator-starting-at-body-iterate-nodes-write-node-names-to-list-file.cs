// Load a local HTML document, create a NodeIterator starting at the body element with CreateNodeIterator, iterate nodes, and write each node name to a list file.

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
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "node_names.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1><p>World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the body element
            HTMLElement body = document.Body;

            // Create a NodeIterator starting at the body element
            INodeIterator iterator = document.CreateNodeIterator(body);

            // Iterate over nodes and write each node name to the list file
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                Node node;
                while ((node = iterator.NextNode()) != null)
                {
                    writer.WriteLine(node.NodeName);
                }
            }

            // Detach the iterator
            iterator.Detach();

            Console.WriteLine("Node names have been written to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}