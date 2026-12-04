// Load a markdown file, replace the third paragraph's text with "Updated content" after clearing children, then save.

using System;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output markdown file paths
            string inputPath = "input.md";
            string outputPath = "output.md";

            // Create a minimal sample markdown file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
@"# Sample Document

First paragraph.

Second paragraph.

Third paragraph to be replaced.

Fourth paragraph.");
            }

            // Convert markdown to HTMLDocument
            HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Get all paragraph elements
            HTMLCollection paragraphs = htmlDoc.Body.GetElementsByTagName("p");

            // Ensure there are at least three paragraphs
            if (paragraphs.Length > 2)
            {
                // Get the third paragraph (zero‑based index)
                HTMLParagraphElement thirdParagraph = (HTMLParagraphElement)paragraphs[2];

                // Clear existing child nodes
                while (thirdParagraph.FirstChild != null)
                {
                    thirdParagraph.RemoveChild(thirdParagraph.FirstChild);
                }

                // Create a new text node with updated content
                Text textNode = htmlDoc.CreateTextNode("Updated content");

                // Append the new text node to the paragraph
                thirdParagraph.AppendChild(textNode);
            }
            else
            {
                Console.WriteLine("The document does not contain at least three paragraphs.");
                return;
            }

            // Convert the modified HTMLDocument back to markdown and save
            MarkdownSaveOptions mdOptions = new MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, mdOptions, outputPath);

            Console.WriteLine($"Modified markdown saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}