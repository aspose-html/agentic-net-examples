// For a supplied Markdown document, create a document with a heading, a paragraph with an InlineLink, and save.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = "# Sample Title\n\nThis is a paragraph with a [link](https://example.com).";

            // Convert markdown to HTMLDocument
            using (MemoryStream markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Get the body element
                var body = document.Body;

                // Create a heading element
                var h1 = (HTMLHeadingElement)document.CreateElement("h1");
                var txtH1 = document.CreateTextNode("Added Heading");
                h1.AppendChild(txtH1);

                // Create a paragraph with an inline link
                var paragraph = (HTMLParagraphElement)document.CreateElement("p");
                var txtBeforeLink = document.CreateTextNode("Visit ");
                paragraph.AppendChild(txtBeforeLink);

                var anchor = (HTMLAnchorElement)document.CreateElement("a");
                anchor.SetAttribute("href", "https://example.com");
                var linkText = document.CreateTextNode("Example");
                anchor.AppendChild(linkText);
                paragraph.AppendChild(anchor);

                // Append heading and paragraph to the body
                body.AppendChild(h1);
                body.AppendChild(paragraph);

                // Save the resulting HTML document
                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine("HTML document saved to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}