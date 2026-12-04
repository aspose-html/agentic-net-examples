// Create an italic Emphasis node around Important using MarkdownSyntaxFactory, insert it into the third paragraph, then save italic_inserted.md.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown with three paragraphs
            string markdownContent = "First paragraph.\n\nSecond paragraph.\n\nThird paragraph.";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(markdownContent));

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

            // Get the third paragraph (index 2)
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length < 3)
            {
                Console.WriteLine("The markdown does not contain three paragraphs.");
                return;
            }
            Aspose.Html.HTMLElement thirdParagraph = paragraphs[2] as Aspose.Html.HTMLElement;

            // Create an italic <em> node with the text "Important"
            Aspose.Html.HTMLElement emNode = document.CreateElement("em") as Aspose.Html.HTMLElement;
            emNode.TextContent = "Important";

            // Insert the <em> node into the third paragraph
            thirdParagraph.AppendChild(emNode);

            // Save the modified HTML to a temporary file
            string tempHtmlPath = "temp.html";
            document.Save(tempHtmlPath);

            // Convert the modified HTML back to markdown
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            string outputPath = "italic_inserted.md";
            Aspose.Html.Converters.Converter.ConvertHTML(tempHtmlPath, options, outputPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}