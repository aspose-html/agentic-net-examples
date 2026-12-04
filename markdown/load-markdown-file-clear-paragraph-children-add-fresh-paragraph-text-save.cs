// Load a markdown file, clear all children of a paragraph before adding new Text node "Fresh paragraph", and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "# Sample Title\n\nOriginal paragraph content.");
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Find the first <p> element
            Aspose.Html.Collections.HTMLCollection paragraphs = document.Body.GetElementsByTagName("p");
            if (paragraphs != null && paragraphs.Length > 0)
            {
                Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)paragraphs[0];

                // Remove all existing child nodes
                while (paragraph.FirstChild != null)
                {
                    paragraph.RemoveChild(paragraph.FirstChild);
                }

                // Add new text node
                Aspose.Html.Dom.Text textNode = document.CreateTextNode("Fresh paragraph");
                paragraph.AppendChild(textNode);
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}