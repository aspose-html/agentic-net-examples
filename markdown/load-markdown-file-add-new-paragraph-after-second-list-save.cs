// Load a markdown file, add a new paragraph after the second list and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "sample.md";
            string outputPath = "output.md";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = @"
# Sample Document

- Item 1
- Item 2

- First list item
- Second list item

- Another list item
- Yet another item
";
                File.WriteAllText(inputPath, sampleMarkdown);
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Find all unordered lists (<ul>) in the document
            Aspose.Html.Collections.HTMLCollection ulLists = document.GetElementsByTagName("ul");

            // If there are at least two lists, insert a new paragraph after the second one
            if (ulLists.Length >= 2)
            {
                // Get the second list element
                Aspose.Html.HTMLElement secondList = (Aspose.Html.HTMLElement)ulLists[1];

                // Create a new paragraph element with text
                Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
                Aspose.Html.Dom.Text textNode = document.CreateTextNode("This is a new paragraph added after the second list.");
                paragraph.AppendChild(textNode);

                // Insert the paragraph after the second list
                secondList.ParentNode.InsertBefore(paragraph, secondList.NextSibling);
            }

            // Save the modified document back to markdown
            Aspose.Html.Saving.MarkdownSaveOptions saveOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine($"Markdown file has been processed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}