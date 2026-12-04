// Create a TreeWalker with a custom MarkdownSyntaxNodeFilter selecting EmphasisSyntaxNode, count them, and write count to emphasis_count.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a Markdown syntax tree
            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            // Build a simple markdown structure with an emphasis node
            var factory = tree.SyntaxFactory;

            var paragraph = factory.Paragraph();

            var text1 = factory.Text("Hello ");
            paragraph.AppendChild(text1);

            var emphasis = factory.Emphasis(Aspose.Html.Toolkit.Markdown.Syntax.Emphasis.Strong);
            var text2 = factory.Text("world");
            emphasis.AppendChild(text2);
            paragraph.AppendChild(emphasis);

            tree.AppendChild(paragraph);

            // Create a TreeWalker with a custom filter that selects EmphasisSyntaxNode
            var walker = tree.CreateTreeWalker(new EmphasisFilter());

            // Initialize the walker at the root
            walker.CurrentNode = tree;

            // Count emphasis nodes
            int count = 0;
            for (var node = walker.CurrentNode; node != null; node = walker.NextNode())
            {
                if (node is Aspose.Html.Toolkit.Markdown.Syntax.EmphasisSyntaxNode)
                {
                    count++;
                }
            }

            // Write the count to a file
            string outputPath = "emphasis_count.txt";
            File.WriteAllText(outputPath, count.ToString());

            Console.WriteLine($"Emphasis nodes count: {count}");
            Console.WriteLine($"Count written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Custom filter that accepts only EmphasisSyntaxNode
class EmphasisFilter : Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNodeFilter
{
    public override short AcceptNode(Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNode node)
    {
        if (node is Aspose.Html.Toolkit.Markdown.Syntax.EmphasisSyntaxNode)
        {
            return Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNodeFilter.FILTER_ACCEPT;
        }
        return Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNodeFilter.FILTER_SKIP;
    }
}