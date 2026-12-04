// For a supplied Markdown document, build an UnorderedList where each item contains a Text node and an InlineImage node, then save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown and output HTML paths
            string markdownPath = "sample.md";
            string outputHtmlPath = "output.html";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(markdownPath))
            {
                string sampleMarkdown = "# Sample Document\n\nFirst item text.\n\nSecond item text.\n\nThird item text.";
                File.WriteAllText(markdownPath, sampleMarkdown);
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Get the <body> element
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];

            // Create a <ul> element and append to body
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");
            body.AppendChild(ul);

            // Get all <p> elements (paragraphs) from the document
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // For each paragraph, create a <li> with text and an inline image
            for (int i = 0; i < paragraphs.Length; i++)
            {
                Aspose.Html.Dom.Element paragraph = paragraphs[i];

                // Create <li> element
                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                ul.AppendChild(li);

                // Add text node from paragraph content
                li.AppendChild(document.CreateTextNode(paragraph.TextContent));

                // Create <img> element
                Aspose.Html.Dom.Element img = document.CreateElement("img");
                img.SetAttribute("src", "https://example.com/image.png");
                img.SetAttribute("alt", "Inline Image");
                img.SetAttribute("width", "64");
                img.SetAttribute("height", "64");

                // Append image to the list item
                li.AppendChild(img);
            }

            // Save the modified document
            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(outputHtmlPath, saveOptions);

            Console.WriteLine("Unordered list with text and images saved to: " + outputHtmlPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}