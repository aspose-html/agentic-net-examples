// Insert an Emphasis node for italic text inside a paragraph and save the markdown document.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create an HTML document
            var document = new Aspose.Html.HTMLDocument();
            var body = document.Body;

            // Create a paragraph
            var paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");

            // Add text before the emphasis
            var beforeText = document.CreateTextNode("This is ");
            paragraph.AppendChild(beforeText);

            // Create an emphasis element for italic text
            var em = (Aspose.Html.HTMLElement)document.CreateElement("em");
            var emText = document.CreateTextNode("italic");
            em.AppendChild(emText);
            paragraph.AppendChild(em);

            // Add text after the emphasis
            var afterText = document.CreateTextNode(" text.");
            paragraph.AppendChild(afterText);

            // Append paragraph to body
            body.AppendChild(paragraph);

            // Convert the HTML document to Markdown
            string htmlContent = document.DocumentElement.OuterHTML;
            string baseUri = "about:blank";
            var options = new Aspose.Html.Saving.MarkdownSaveOptions();
            string tempPath = Path.GetTempFileName();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, tempPath);
            string markdown = File.ReadAllText(tempPath);
            File.Delete(tempPath);

            // Save the Markdown to a file
            string outputPath = "output.md";
            File.WriteAllText(outputPath, markdown);

            Console.WriteLine("Markdown conversion completed. File saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}