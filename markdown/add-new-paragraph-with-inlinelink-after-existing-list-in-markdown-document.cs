// For a supplied Markdown document, add a new paragraph containing an InlineLink after an existing list, then save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output markdown file paths
            string inputPath = "input.md";
            string outputPath = "output.md";

            // Create a minimal sample markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "- Item 1\n- Item 2\n");
            }

            // Convert the markdown file to an HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Locate the first unordered list (<ul>) in the document
            Aspose.Html.Collections.HTMLCollection lists = document.GetElementsByTagName("ul");
            if (lists.Length == 0)
                throw new InvalidOperationException("No <ul> element found in the document.");

            Aspose.Html.HTMLElement list = (Aspose.Html.HTMLElement)lists[0];

            // Create a new paragraph element
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");

            // Create an anchor (inline link) element
            Aspose.Html.HTMLAnchorElement anchor = (Aspose.Html.HTMLAnchorElement)document.CreateElement("a");
            anchor.SetAttribute("href", "https://example.com");
            anchor.AppendChild(document.CreateTextNode("Example Link"));

            // Append the anchor to the paragraph
            paragraph.AppendChild(anchor);

            // Insert the new paragraph after the existing list
            Aspose.Html.HTMLElement body = document.Body;
            Node nextSibling = list.NextSibling;
            if (nextSibling != null)
                body.InsertBefore(paragraph, nextSibling);
            else
                body.AppendChild(paragraph);

            // Convert the modified HTMLDocument back to markdown and save
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}