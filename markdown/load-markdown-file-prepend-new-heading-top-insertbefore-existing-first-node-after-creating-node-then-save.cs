// Load a markdown file, prepend a new heading at the top using InsertBefore with the existing first node after creating node, then save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.md";
            string outputPath = "output.md";

            // Ensure a sample markdown file exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Title\n\nThis is sample markdown content.");
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Create new heading element
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h1");
            Aspose.Html.Dom.Text txtH1 = document.CreateTextNode("New Heading");
            h1.AppendChild(txtH1);

            // Insert the heading before the first node in the body
            Aspose.Html.HTMLElement body = document.Body;
            Node firstNode = body.FirstChild;
            if (firstNode != null)
            {
                body.InsertBefore(h1, firstNode);
            }
            else
            {
                body.AppendChild(h1);
            }

            // Convert the modified HTMLDocument back to markdown and save
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);

            Console.WriteLine($"Markdown file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}