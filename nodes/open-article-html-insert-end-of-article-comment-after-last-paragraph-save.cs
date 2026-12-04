// Open article.html, insert a comment 'End of article' after last paragraph, and save comment_added.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "article.html";
            string outputPath = "comment_added.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all paragraph elements
            HTMLCollection paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length == 0)
                throw new InvalidOperationException("No paragraph elements found in the document.");

            // Get the last paragraph
            Aspose.Html.Dom.Element lastParagraph = paragraphs[paragraphs.Length - 1];

            // Create a comment node
            Aspose.Html.Dom.Comment commentNode = document.CreateComment("End of article");

            // Insert the comment after the last paragraph
            lastParagraph.ParentNode.InsertBefore(commentNode, lastParagraph.NextSibling);

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Comment added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}