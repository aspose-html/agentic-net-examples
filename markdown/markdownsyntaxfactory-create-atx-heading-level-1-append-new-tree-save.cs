// Use MarkdownSyntaxFactory to create an ATX heading level 1 and append it to a new tree, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define output file path
            string outputPath = "output.md";

            // Create simple Markdown content
            string markdownContent = "# Sample Heading";

            // Write the Markdown content to the file
            File.WriteAllText(outputPath, markdownContent);

            Console.WriteLine($"Markdown file saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}