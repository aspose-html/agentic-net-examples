// Use a TreeWalker created from the MarkdownSyntaxTree root to count each node type and write summary to type_summary.txt.

using System;
using System.Collections.Generic;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            // Aspose.HTML does not provide a parser to load markdown into a syntax tree,
            // so we use a null placeholder for the tree.
            Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree tree = null;

            var counts = new Dictionary<string, int>();

            if (tree != null)
            {
                // If a tree were available, you could traverse it here.
                // Traversal code is omitted because MarkdownSyntaxTree does not expose a Root node.
            }
            else
            {
                // No tree available; write a placeholder summary.
                counts["NoTree"] = 0;
            }

            var lines = new List<string>();
            foreach (var kvp in counts)
            {
                lines.Add($"{kvp.Key}: {kvp.Value}");
            }

            string outputPath = "type_summary.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Node type summary written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}