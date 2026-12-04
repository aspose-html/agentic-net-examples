// Find every EmphasisSyntaxNode, replace its inner TextSyntaxNode with uppercase text via MarkdownSyntaxFactory.Text, and save as emphasis_upper.md.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a Markdown syntax tree with sample content containing emphasis
            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();
            var factory = tree.SyntaxFactory;

            // Paragraph: "This is *sample* text."
            var paragraph = factory.Paragraph();
            paragraph.AppendChild(factory.Text("This is "));

            // Emphasis node (italic)
            var emphasis = factory.Emphasis(Aspose.Html.Toolkit.Markdown.Syntax.Emphasis.Undefined);
            emphasis.AppendChild(factory.Text("sample"));
            paragraph.AppendChild(emphasis);

            paragraph.AppendChild(factory.Text(" text."));

            // Add paragraph to the tree
            tree.AppendChild(paragraph);

            // Traverse the tree and replace inner text of each EmphasisSyntaxNode with uppercase text
            var iterator = tree.CreateNodeIterator(new EmphasisNodeFilter());
            Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNode node;
            while ((node = iterator.NextNode()) != null)
            {
                var emphasisNode = node as Aspose.Html.Toolkit.Markdown.Syntax.EmphasisSyntaxNode;
                if (emphasisNode != null && emphasisNode.FirstChild is Aspose.Html.Toolkit.Markdown.Syntax.TextSyntaxNode textNode)
                {
                    string upper = textNode.Value.ToUpperInvariant();
                    var newTextNode = factory.Text(upper);
                    emphasisNode.ReplaceChild(newTextNode, textNode);
                }
            }

            // Save the modified markdown to a file
            string outputPath = "emphasis_upper.md";
            tree.Save(outputPath);
            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Filter to select EmphasisSyntaxNode nodes
class EmphasisNodeFilter : Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNodeFilter
{
    public override short AcceptNode(Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNode node)
    {
        if (node is Aspose.Html.Toolkit.Markdown.Syntax.EmphasisSyntaxNode)
            return FILTER_ACCEPT;
        return FILTER_SKIP;
    }
}