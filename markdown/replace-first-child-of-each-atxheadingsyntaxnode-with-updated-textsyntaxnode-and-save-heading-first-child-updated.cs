// Replace the first child of every AtxHeadingSyntaxNode with a new TextSyntaxNode containing Updated, then save heading_first_child_updated.md.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output markdown file paths
            string inputPath = "heading_first_child.md";
            string outputPath = "heading_first_child_updated.md";

            // Create a minimal sample markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = "# Title\n## Subtitle\nSome paragraph.\n### Subsubheading\n";
                File.WriteAllText(inputPath, sampleMarkdown);
            }

            // Convert the markdown file to an HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Select all heading elements (h1 to h6)
            Aspose.Html.Collections.NodeList headings = htmlDoc.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            // Replace the first child of each heading with a new text node containing "Updated"
            foreach (Aspose.Html.Dom.Node node in headings)
            {
                Aspose.Html.HTMLElement heading = node as Aspose.Html.HTMLElement;
                if (heading != null)
                {
                    Aspose.Html.Dom.Node firstChild = heading.FirstChild;
                    Aspose.Html.Dom.Text newText = (Aspose.Html.Dom.Text)htmlDoc.CreateTextNode("Updated");
                    if (firstChild != null)
                    {
                        heading.ReplaceChild(newText, firstChild);
                    }
                    else
                    {
                        heading.AppendChild(newText);
                    }
                }
            }

            // Convert the modified HTMLDocument back to markdown and save
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, mdOptions, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}