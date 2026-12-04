// Load a markdown file, add a new unordered list after the first paragraph and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output markdown file paths
            string inputPath = "sample.md";
            string outputPath = "modified.md";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Title\n\nThis is the first paragraph.\n\nAnother paragraph.");
            }

            // Convert markdown to an HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Find the first paragraph element
            Aspose.Html.HTMLElement firstParagraph = (Aspose.Html.HTMLElement)document.QuerySelector("p");
            if (firstParagraph == null)
            {
                throw new InvalidOperationException("No paragraph element found in the document.");
            }

            // Create an unordered list element
            Aspose.Html.HTMLUListElement ul = (Aspose.Html.HTMLUListElement)document.CreateElement("ul");

            // Add list items to the unordered list
            for (int i = 1; i <= 3; i++)
            {
                Aspose.Html.HTMLLIElement li = (Aspose.Html.HTMLLIElement)document.CreateElement("li");
                Aspose.Html.Dom.Text textNode = document.CreateTextNode($"Item {i}");
                li.AppendChild(textNode);
                ul.AppendChild(li);
            }

            // Insert the unordered list after the first paragraph
            Node parent = firstParagraph.ParentNode;
            Node nextSibling = firstParagraph.NextSibling;
            parent.InsertBefore(ul, nextSibling);

            // Save the modified document back to markdown
            MarkdownSaveOptions saveOptions = new MarkdownSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine($"Modified markdown saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}