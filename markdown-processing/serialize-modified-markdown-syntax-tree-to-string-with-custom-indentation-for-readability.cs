// Serialize the modified MarkdownSyntaxTree to a string with custom indentation for readability.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new Markdown syntax tree
            Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            // Add a heading node
            Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNode heading = tree.SyntaxFactory.AtxHeading("Sample Heading");
            tree.AppendChild(heading);

            // Add a paragraph node with text
            Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNode paragraph = tree.SyntaxFactory.Paragraph();
            paragraph.AppendChild(tree.SyntaxFactory.Text("This is a sample paragraph."));
            tree.AppendChild(paragraph);

            // Save the tree to a temporary file
            string tempPath = Path.GetTempFileName();
            tree.Save(tempPath);

            // Read the generated markdown
            string markdown = File.ReadAllText(tempPath);
            File.Delete(tempPath);

            // Apply custom indentation (indent all lines except the first)
            string[] lines = markdown.Split(new[] { '\n' }, StringSplitOptions.None);
            for (int i = 1; i < lines.Length; i++)
            {
                lines[i] = "    " + lines[i];
            }
            string indentedMarkdown = string.Join("\n", lines);

            // Output the result
            Console.WriteLine("Indented Markdown Output:");
            Console.WriteLine(indentedMarkdown);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}