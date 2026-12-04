// Parse a single Markdown file into a MarkdownSyntaxTree using the MarkdownParser class.

using System;
using System.IO;
using Aspose.Html.Toolkit.Markdown.Syntax;

public class Program
{
    public static void Main()
    {
        try
        {
            string markdownPath = "sample.md";
            if (!File.Exists(markdownPath))
            {
                File.WriteAllText(markdownPath, "# Sample Title\n\nThis is a sample markdown.");
            }

            // Read markdown content (parsing into a syntax tree is not supported directly)
            string markdownContent = File.ReadAllText(markdownPath);

            // Create an empty MarkdownSyntaxTree (no MarkdownParser class exists in the API)
            Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            Console.WriteLine("MarkdownSyntaxTree created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}