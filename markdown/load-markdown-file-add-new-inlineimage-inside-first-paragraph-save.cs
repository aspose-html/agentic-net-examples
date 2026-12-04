// Load a markdown file, add a new InlineImage inside the first paragraph and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and sample content
            string sourcePath = "sample.md";
            string markdownContent = "# Sample Document\n\nThis is the first paragraph of the markdown file.\n\nAnother paragraph follows.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Get all paragraph elements
            HTMLCollection paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length >= 1)
            {
                // Create an <img> element
                Element img = document.CreateElement("img");
                img.SetAttribute("src", "https://docs.aspose.com/html/images/aspose-html-for-net.png");
                img.SetAttribute("alt", "Aspose.HTML for .NET Product Logo");
                img.SetAttribute("width", "128");
                img.SetAttribute("height", "128");

                // Insert the image after the first paragraph
                Element firstParagraph = paragraphs[0];
                firstParagraph.ParentNode.InsertBefore(img, firstParagraph.NextSibling);
            }

            // Save the modified document
            string outputPath = "output.html";
            HTMLSaveOptions saveOptions = new HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Markdown converted, image inserted, and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}