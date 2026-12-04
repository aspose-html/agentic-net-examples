// Load a markdown file, insert a new paragraph after the first heading using InsertBefore with the existing first node, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Heading\n\nInitial content.");
            }

            // Convert markdown to HTMLDocument
            HTMLDocument doc = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);
            HTMLElement body = doc.Body;

            // Locate the first heading element (h1–h6)
            Node firstNode = body.FirstChild;
            HTMLHeadingElement heading = firstNode as HTMLHeadingElement;

            if (heading == null)
            {
                // Fallback: search for any <h1> element
                HTMLCollection h1Collection = doc.GetElementsByTagName("h1");
                if (h1Collection.Length > 0)
                {
                    heading = h1Collection[0] as HTMLHeadingElement;
                }
            }

            if (heading != null)
            {
                // Create a new paragraph element
                HTMLParagraphElement newParagraph = (HTMLParagraphElement)doc.CreateElement("p");
                Text paragraphText = doc.CreateTextNode("This paragraph was inserted after the first heading.");
                newParagraph.AppendChild(paragraphText);

                // Insert the paragraph after the heading using InsertBefore
                Node referenceNode = heading.NextSibling;
                if (referenceNode != null)
                {
                    body.InsertBefore(newParagraph, referenceNode);
                }
                else
                {
                    body.AppendChild(newParagraph);
                }
            }

            // Save the modified document
            doc.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}