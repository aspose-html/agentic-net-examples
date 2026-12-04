// Load a markdown file, duplicate the first paragraph by cloning its children into a new paragraph node, append, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare input markdown file
            string inputPath = "sample.md";
            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = "# Sample Title\n\nThis is the first paragraph.\n\nThis is the second paragraph.";
                File.WriteAllText(inputPath, sampleMarkdown);
            }

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Get the body element
            HTMLElement body = document.Body;

            // Find the first paragraph element
            HTMLCollection paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length == 0)
            {
                Console.WriteLine("No paragraph elements found in the document.");
                return;
            }

            HTMLParagraphElement firstParagraph = (HTMLParagraphElement)paragraphs[0];

            // Create a new paragraph element
            HTMLParagraphElement newParagraph = (HTMLParagraphElement)document.CreateElement("p");

            // Clone children of the first paragraph into the new paragraph
            Aspose.Html.Collections.NodeList childNodes = firstParagraph.ChildNodes;
            for (int i = 0; i < childNodes.Length; i++)
            {
                Node child = childNodes[i];
                Node clonedChild = child.CloneNode(true);
                newParagraph.AppendChild(clonedChild);
            }

            // Append the new paragraph to the body
            body.AppendChild(newParagraph);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}