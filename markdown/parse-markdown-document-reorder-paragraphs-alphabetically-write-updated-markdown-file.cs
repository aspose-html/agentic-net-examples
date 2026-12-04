// Parse a Markdown document, reorder its paragraphs alphabetically, and write the updated Markdown file.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown file
            string sourcePath = "sample.md";
            string markdownContent = "# Sample Document\n\nApple paragraph.\n\nBanana paragraph.\n\nCherry paragraph.\n";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Collect paragraph elements
            var paragraphList = new List<Aspose.Html.HTMLParagraphElement>();
            Aspose.Html.Collections.HTMLCollection pCollection = document.GetElementsByTagName("p");
            for (int i = 0; i < pCollection.Length; i++)
            {
                var p = (Aspose.Html.HTMLParagraphElement)pCollection[i];
                paragraphList.Add(p);
            }

            // Sort paragraphs alphabetically by their inner text
            paragraphList.Sort((a, b) =>
            {
                string textA = a.InnerHTML ?? string.Empty;
                string textB = b.InnerHTML ?? string.Empty;
                return string.Compare(textA, textB, StringComparison.Ordinal);
            });

            // Remove existing paragraphs from the body
            while (pCollection.Length > 0)
            {
                body.RemoveChild(pCollection[0]);
            }

            // Append sorted paragraphs back to the body
            foreach (var p in paragraphList)
            {
                body.AppendChild(p);
            }

            // Convert the modified HTMLDocument back to Markdown
            string outputPath = "sorted.md";
            Aspose.Html.Saving.MarkdownSaveOptions options = Aspose.Html.Saving.MarkdownSaveOptions.Git;
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Paragraphs reordered and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}