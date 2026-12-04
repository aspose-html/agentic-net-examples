// Load a markdown file, add a new InlineLink inside the first paragraph and save.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.md";
            string outputPath = "output.md";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample\n\nThis is a paragraph.");
            }

            // Load markdown and convert to HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Get the first paragraph element
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)htmlDoc.GetElementsByTagName("p").First();

            // Create a new inline link
            Aspose.Html.HTMLElement link = (Aspose.Html.HTMLElement)htmlDoc.CreateElement("a");
            link.SetAttribute("href", "https://example.com");
            Aspose.Html.Dom.Text linkText = htmlDoc.CreateTextNode("Example");
            link.AppendChild(linkText);

            // Append the link to the paragraph
            paragraph.AppendChild(link);

            // Save the modified document back to markdown
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, mdOptions, outputPath);

            Console.WriteLine("Processed markdown saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}