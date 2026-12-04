// Replace double spaces with single spaces in all text nodes to improve readability.

using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with double spaces
            string htmlContent = "<html><body><p>This  is  a  paragraph  with  double  spaces.</p><div>Another  line  with  extra  spaces.</div></body></html>";

            // Load HTML from string using two-argument constructor (content, baseUri)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Get all elements in the document
                HTMLCollection allElements = document.GetElementsByTagName("*");

                for (int i = 0; i < allElements.Length; i++)
                {
                    // Each item is an Element
                    Element element = (Element)allElements[i];

                    // Iterate over child nodes of the element
                    Aspose.Html.Collections.NodeList children = element.ChildNodes;
                    for (int j = 0; j < children.Length; j++)
                    {
                        Node node = children[j];
                        // Check if the node is a text node
                        if (node.NodeType == Aspose.Html.Dom.Node.TEXT_NODE)
                        {
                            // Replace double (or more) spaces with a single space
                            string original = node.TextContent;
                            string cleaned = Regex.Replace(original, " {2,}", " ");
                            if (original != cleaned)
                            {
                                node.TextContent = cleaned;
                            }
                        }
                    }
                }

                // Save the modified document
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
                document.Save(outputPath);
                Console.WriteLine($"Modified HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}