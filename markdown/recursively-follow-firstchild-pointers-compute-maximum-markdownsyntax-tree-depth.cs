// Recursively follow FirstChild pointers to compute maximum MarkdownSyntaxTree depth and save the value to tree_depth.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a sample MarkdownSyntaxTree with nested nodes
            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            var table = tree.SyntaxFactory.Table();
            var row = tree.SyntaxFactory.TableRow();
            var cell = tree.SyntaxFactory.TableCell();
            var paragraph = tree.SyntaxFactory.Paragraph(); // Paragraph has no arguments
            var textNode = tree.SyntaxFactory.Text("Hello");

            paragraph.AppendChild(textNode);
            cell.AppendChild(paragraph);
            row.AppendChild(cell);
            table.AppendChild(row);
            tree.AppendChild(table);

            // Compute maximum depth recursively
            int maxDepth = GetDepth(tree);

            // Save the depth value to a text file
            string outputPath = "tree_depth.txt";
            File.WriteAllText(outputPath, maxDepth.ToString());

            Console.WriteLine($"Maximum MarkdownSyntaxTree depth: {maxDepth}");
            Console.WriteLine($"Depth saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }

    static int GetDepth(Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNode node)
    {
        if (node == null)
            return 0;

        int maxChildDepth = 0;
        for (var child = node.FirstChild; child != null; child = child.NextSibling)
        {
            int childDepth = GetDepth(child);
            if (childDepth > maxChildDepth)
                maxChildDepth = childDepth;
        }

        return 1 + maxChildDepth;
    }
}