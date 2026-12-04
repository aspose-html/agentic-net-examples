// For a supplied Markdown document, add a new paragraph containing both bold and italic Emphasis nodes after an existing heading, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.md";
            string outputPath = "output.md";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Heading\n\nOriginal paragraph.");
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Find the first heading (e.g., h1)
            Aspose.Html.Collections.HTMLCollection headings = document.GetElementsByTagName("h1");
            if (headings.Length == 0)
                throw new InvalidOperationException("No heading found in the document.");

            Aspose.Html.HTMLHeadingElement heading = (Aspose.Html.HTMLHeadingElement)headings[0];

            // Create a new paragraph element
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");

            // Create <strong><em>New emphasized text</em></strong>
            Aspose.Html.HTMLElement strong = (Aspose.Html.HTMLElement)document.CreateElement("strong");
            Aspose.Html.HTMLElement em = (Aspose.Html.HTMLElement)document.CreateElement("em");
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("This is a new paragraph with bold and italic text.");

            // Build the hierarchy: strong -> em -> text
            em.AppendChild(textNode);
            strong.AppendChild(em);
            paragraph.AppendChild(strong);

            // Insert the new paragraph after the heading
            Aspose.Html.Dom.Node nextSibling = heading.NextSibling;
            if (nextSibling != null)
            {
                body.InsertBefore(paragraph, nextSibling);
            }
            else
            {
                body.AppendChild(paragraph);
            }

            // Convert the modified HTMLDocument back to Markdown and save
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);

            Console.WriteLine($"Modified markdown saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}