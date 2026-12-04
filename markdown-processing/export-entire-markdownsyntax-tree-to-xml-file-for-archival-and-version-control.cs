// Export the entire MarkdownSyntaxTree to an XML file for archival and version control purposes.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create an empty Markdown syntax tree
            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            // Define the output XML file path
            string outputPath = "markdown_tree.xml";

            // Export the entire MarkdownSyntaxTree to XML
            tree.Save(outputPath);

            Console.WriteLine($"Markdown syntax tree has been saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}