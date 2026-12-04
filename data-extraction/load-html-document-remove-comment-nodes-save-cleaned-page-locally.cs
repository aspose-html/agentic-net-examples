// Load an HTML document, remove all comment nodes, and save the cleaned page locally.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html>\n<html>\n<head>\n<title>Sample</title>\n</head>\n<body>\n<!-- Sample comment -->\n<p>Hello World</p>\n</body>\n</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Remove comment nodes
            RemoveComments(document.DocumentElement);

            // Save cleaned document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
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