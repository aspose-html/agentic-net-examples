// Load a markdown file, prepend a new paragraph at the top using InsertBefore with the existing first node after creating node, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output markdown file paths
            string inputPath = "sample.md";
            string outputPath = "output.md";

            // Create a minimal sample markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Title\n\nOriginal markdown content.");
            }

            // Load the markdown file and convert it to an HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a new paragraph element with text
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("This is a new paragraph added at the top.");
            paragraph.AppendChild(textNode);

            // Insert the new paragraph before the existing first child of the body
            Aspose.Html.Dom.Node firstNode = body.FirstChild;
            if (firstNode != null)
            {
                body.InsertBefore(paragraph, firstNode);
            }
            else
            {
                body.AppendChild(paragraph);
            }

            // Save the modified document back to markdown
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);

            Console.WriteLine("Markdown file processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}