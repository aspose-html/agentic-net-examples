// Initialize a MarkdownSyntaxTree with default Configuration and save an empty markdown file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create default configuration
            var config = new Aspose.Html.Configuration();

            // Initialize an empty Markdown syntax tree with the configuration
            var markdownTree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree(config);

            // Define the output markdown file path
            string outputPath = "empty.md";

            // Save the empty markdown file
            markdownTree.Save(outputPath);

            Console.WriteLine($"Empty markdown file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}