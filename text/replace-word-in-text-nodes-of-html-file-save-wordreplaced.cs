// Replace a specific word in all text nodes of a loaded HTML file and save as wordReplaced.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "wordReplaced.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>This is an oldWord in a paragraph.</p><div>Another oldWord here.</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Get all elements in the document
                HTMLCollection allElements = document.GetElementsByTagName("*");

                // Iterate over each element
                foreach (Element element in allElements)
                {
                    // Iterate over child nodes of the element
                    Aspose.Html.Collections.NodeList childNodes = element.ChildNodes;
                    for (int i = 0; i < childNodes.Length; i++)
                    {
                        Node node = childNodes[i];
                        // Check if the node is a text node
                        if (node.NodeType == Aspose.Html.Dom.Node.TEXT_NODE)
                        {
                            // Cast to Text node to access its data
                            Text textNode = (Text)node;
                            // Replace the specific word
                            string replaced = textNode.Data.Replace("oldWord", "newWord");
                            textNode.Data = replaced;
                        }
                    }
                }

                // Save the modified document
                document.Save(outputPath);
            }

            Console.WriteLine("Word replacement completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}