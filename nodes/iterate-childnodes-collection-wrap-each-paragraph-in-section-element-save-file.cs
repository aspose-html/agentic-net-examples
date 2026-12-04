// Iterate ChildNodes collection, wrap each paragraph in a section element, and save the file.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            // Create a new HTML document with sample content
            HTMLDocument doc = new HTMLDocument();
            HTMLElement body = doc.Body;

            // Add sample paragraphs
            HTMLParagraphElement p1 = (HTMLParagraphElement)doc.CreateElement("p");
            p1.AppendChild(doc.CreateTextNode("First paragraph."));
            body.AppendChild(p1);

            HTMLParagraphElement p2 = (HTMLParagraphElement)doc.CreateElement("p");
            p2.AppendChild(doc.CreateTextNode("Second paragraph."));
            body.AppendChild(p2);

            // Collect paragraph nodes to wrap
            List<Node> paragraphs = new List<Node>();
            for (int i = 0; i < body.ChildNodes.Length; i++)
            {
                Node node = body.ChildNodes[i];
                if (node.NodeType == Node.ELEMENT_NODE && node is HTMLParagraphElement)
                {
                    paragraphs.Add(node);
                }
            }

            // Wrap each paragraph in a <section> element
            foreach (Node paragraph in paragraphs)
            {
                HTMLElement section = (HTMLElement)doc.CreateElement("section");
                // Insert the section before the paragraph
                body.InsertBefore(section, paragraph);
                // Move the paragraph inside the section
                section.AppendChild(paragraph);
            }

            // Save the modified document
            doc.Save(outputPath);
            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}