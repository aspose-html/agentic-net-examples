// Use MarkdownSyntaxFactory to create a Paragraph node and append multiple Text nodes, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.md";

            // Create a new Markdown syntax tree
            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            // Build a paragraph node using the factory
            var paragraph = tree.SyntaxFactory.Paragraph();

            // Create multiple text nodes
            var textNode1 = tree.SyntaxFactory.Text("Hello ");
            var textNode2 = tree.SyntaxFactory.Text("World");
            var textNode3 = tree.SyntaxFactory.Text("! This is a sample paragraph.");

            // Append text nodes to the paragraph
            paragraph.AppendChild(textNode1);
            paragraph.AppendChild(textNode2);
            paragraph.AppendChild(textNode3);

            // Append the paragraph to the tree
            tree.AppendChild(paragraph);

            // Save the markdown document
            tree.Save(outputPath);

            Console.WriteLine($"Markdown file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}