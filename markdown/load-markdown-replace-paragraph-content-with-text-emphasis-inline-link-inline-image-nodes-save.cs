// Load a markdown file, replace a paragraph's content with a sequence of Text, Emphasis, InlineLink, and InlineImage nodes, then save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = "# Sample Title\n\nThis is the first paragraph.\n\nSecond paragraph.";
                File.WriteAllText(inputPath, sampleMarkdown);
            }

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Get all paragraph elements
            HTMLCollection paragraphs = document.GetElementsByTagName("p");

            if (paragraphs.Length > 0)
            {
                Element targetParagraph = paragraphs[0];
                HTMLElement para = (HTMLElement)targetParagraph;
                para.InnerHTML = "";

                // Text node
                Text text1 = document.CreateTextNode("This is ");

                // Emphasis element with text
                Element em = document.CreateElement("em");
                Text emText = document.CreateTextNode("emphasized");
                em.AppendChild(emText);

                // Additional text
                Text text2 = document.CreateTextNode(" text with a ");

                // Inline link element
                Element link = document.CreateElement("a");
                link.SetAttribute("href", "https://example.com");
                Text linkText = document.CreateTextNode("link");
                link.AppendChild(linkText);

                // More text
                Text text3 = document.CreateTextNode(" and an image: ");

                // Inline image element
                Element img = document.CreateElement("img");
                img.SetAttribute("src", "https://example.com/image.png");
                img.SetAttribute("alt", "Sample Image");
                img.SetAttribute("width", "100");
                img.SetAttribute("height", "100");

                // Append nodes to paragraph
                para.AppendChild(text1);
                para.AppendChild(em);
                para.AppendChild(text2);
                para.AppendChild(link);
                para.AppendChild(text3);
                para.AppendChild(img);
            }

            // Save the modified document
            HTMLSaveOptions saveOptions = new HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}