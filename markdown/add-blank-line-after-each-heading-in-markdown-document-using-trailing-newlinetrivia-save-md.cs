// Add a blank line after each heading in a supplied Markdown document through trailing NewLineTrivia and save MD.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content with headings
            string markdownContent = "# Title\nSome text.\n## Subtitle\nMore text.\n### Subsubtitle\nEnd.";
            string baseUri = "about:blank";

            // Convert markdown to HTMLDocument
            using (MemoryStream mdStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(markdownContent)))
            {
                HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(mdStream, baseUri);

                // Select all heading elements
                Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                // Insert a blank paragraph after each heading
                for (int i = 0; i < headings.Length; i++)
                {
                    Node heading = headings[i];
                    HTMLParagraphElement blankParagraph = (HTMLParagraphElement)document.CreateElement("p");
                    Text spaceText = document.CreateTextNode(" ");
                    blankParagraph.AppendChild(spaceText);

                    Node parent = heading.ParentNode;
                    Node nextSibling = heading.NextSibling;
                    parent.InsertBefore(blankParagraph, nextSibling);
                }

                // Save the modified document back to markdown
                string outputPath = "output.md";
                MarkdownSaveOptions options = new MarkdownSaveOptions();
                document.Save(outputPath, options);

                Console.WriteLine("Conversion completed. Markdown saved at " + Path.GetFullPath(outputPath));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}