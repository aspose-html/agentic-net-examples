// Build a paragraph node containing a single Text node "Sample paragraph" and save to markdown.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "sample.md";

            var document = new Aspose.Html.HTMLDocument();
            var body = document.Body;

            var paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            var textNode = document.CreateTextNode("Sample paragraph");
            paragraph.AppendChild(textNode);
            body.AppendChild(paragraph);

            var options = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Markdown saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}