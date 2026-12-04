// Traverse the complete supplied MarkdownSyntaxTree with a root-based TreeWalker, count all visited nodes, and save a local text report.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a simple MarkdownSyntaxTree
            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();
            var factory = tree.SyntaxFactory;
            var paragraph = factory.Paragraph();
            var textNode = factory.Text("Sample text");
            paragraph.AppendChild(textNode);
            tree.AppendChild(paragraph);

            // Create a root‑based TreeWalker
            var walker = tree.CreateTreeWalker((Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNode)tree);
            int nodeCount = 0;
            Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNode currentNode;
            while ((currentNode = walker.NextNode()) != null)
            {
                nodeCount++;
            }

            // Save the report
            string reportPath = "markdown_report.txt";
            string reportContent = $"Total visited nodes: {nodeCount}";
            File.WriteAllText(reportPath, reportContent);
            Console.WriteLine($"Report saved to {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}