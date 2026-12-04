// Replace every occurrence of the word example in TextSyntaxNode children with sample using MarkdownSyntaxFactory.Text, then save replaced_examples.md.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "replaced_examples.md";

            // Create a new Markdown syntax tree
            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            // Get the factory instance from the tree
            var factory = tree.SyntaxFactory;

            // Build a sample paragraph with text containing the word "example"
            var paragraph = factory.Paragraph();
            var textNode = factory.Text("This is an example text with another example.");
            paragraph.AppendChild(textNode);
            tree.AppendChild(paragraph);

            // Replace occurrences of "example" with "sample" in all TextSyntaxNode children
            ReplaceTextNodes(tree, factory);

            // Save the modified markdown to a file
            tree.Save(outputPath);

            Console.WriteLine("Markdown saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static void ReplaceTextNodes(Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNode node, Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxFactory factory)
    {
        for (var child = node.FirstChild; child != null; child = child.NextSibling)
        {
            if (child is Aspose.Html.Toolkit.Markdown.Syntax.TextSyntaxNode textNode)
            {
                string original = textNode.Value;
                string replaced = original.Replace("example", "sample");
                if (!original.Equals(replaced))
                {
                    var newTextNode = factory.Text(replaced);
                    // Replace the old text node with the new one
                    node.ReplaceChild(newTextNode, textNode);
                }
            }
            else
            {
                // Recursively process child nodes
                ReplaceTextNodes(child, factory);
            }
        }
    }
}