// Remove all empty paragraph nodes from the syntax tree to clean up the document structure.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
@"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<p>First paragraph with text.</p>
<p>   </p>
<p></p>
<p>Second paragraph.</p>
</body>
</html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all paragraph elements
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // Collect empty paragraphs
            List<Aspose.Html.Dom.Node> nodesToRemove = new List<Aspose.Html.Dom.Node>();
            for (int i = 0; i < paragraphs.Length; i++)
            {
                Aspose.Html.Dom.Node node = paragraphs[i];
                Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    string text = element.TextContent;
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        nodesToRemove.Add(node);
                    }
                }
            }

            // Remove collected nodes from the DOM
            foreach (Aspose.Html.Dom.Node node in nodesToRemove)
            {
                Aspose.Html.Dom.Node parent = node.ParentNode;
                if (parent != null)
                {
                    parent.RemoveChild(node);
                }
            }

            // Save the cleaned document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}