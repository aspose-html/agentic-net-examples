// Add an HTML comment containing line numbers before each paragraph node for debugging purposes.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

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
<p>First paragraph.</p>
<p>Second paragraph.</p>
<p>Third paragraph.</p>
</body>
</html>");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get all paragraph elements
            HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // Insert a comment with line numbers before each paragraph
            for (int i = 0; i < paragraphs.Length; i++)
            {
                // Cast the node to HTMLElement
                HTMLElement paragraph = paragraphs[i] as HTMLElement;
                if (paragraph == null)
                    continue;

                // Create comment node
                Comment comment = document.CreateComment($"Line {i + 1}");

                // Insert comment before the paragraph
                Node parent = paragraph.ParentNode;
                parent.InsertBefore(comment, paragraph);
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Document processed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}