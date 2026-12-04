// Use MarkdownSyntaxFactory to create an InlineLink node and append to a paragraph, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.md";

            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();
            var factory = tree.SyntaxFactory;

            var paragraph = factory.Paragraph();
            var link = factory.InlineLink("Aspose", "https://aspose.com", null);
            paragraph.AppendChild(link);
            tree.AppendChild(paragraph);
            tree.Save(outputPath);

            Console.WriteLine("Markdown saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}