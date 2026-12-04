// Insert an Emphasis node for bold text inside a paragraph and serialize the markdown file.

using System;
using System.IO;
using System.Text;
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
            // Sample markdown content
            string markdown = "This is a sample paragraph.";

            // Convert markdown to HTMLDocument
            byte[] markdownBytes = Encoding.UTF8.GetBytes(markdown);
            using (MemoryStream stream = new MemoryStream(markdownBytes))
            {
                HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Locate the first paragraph element
                HTMLParagraphElement paragraph = (HTMLParagraphElement)document.QuerySelector("p");
                if (paragraph != null)
                {
                    // Create <strong> element for bold emphasis
                    HTMLElement strong = (HTMLElement)document.CreateElement("strong");
                    Text boldText = document.CreateTextNode("bold");
                    strong.AppendChild(boldText);

                    // Insert the emphasis node into the paragraph
                    paragraph.AppendChild(strong);
                }

                // Serialize the modified HTML back to markdown
                string htmlContent = document.DocumentElement.OuterHTML;
                MarkdownSaveOptions options = new MarkdownSaveOptions();
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.md");
                Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, "about:blank", options, outputPath);

                // Display the resulting markdown
                string resultMarkdown = File.ReadAllText(outputPath);
                Console.WriteLine("Converted Markdown:");
                Console.WriteLine(resultMarkdown);
                Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}