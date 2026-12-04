// Remove all Markdown comments from the document to produce a clean version without annotations.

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
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><!-- Sample comment --><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document from the file path
            HTMLDocument document = new HTMLDocument(inputPath);

            // Remove all comment nodes from the document
            RemoveComments(document.DocumentElement);

            // Save the cleaned document
            document.Save(outputPath);

            System.Console.WriteLine("Comments removed and document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void RemoveComments(Node node)
    {
        Node child = node.FirstChild;
        while (child != null)
        {
            Node next = child.NextSibling;
            if (child.NodeName == "#comment")
            {
                node.RemoveChild(child);
            }
            else
            {
                RemoveComments(child);
            }
            child = next;
        }
    }
}