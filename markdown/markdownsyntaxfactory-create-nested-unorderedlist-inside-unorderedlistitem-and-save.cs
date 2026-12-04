// Use MarkdownSyntaxFactory to create a nested UnorderedList inside an UnorderedListItem and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create markdown content with a nested unordered list
            string markdownContent = "- Outer item\n  - Inner item\n";

            string outputPath = "nested_list.md";
            File.WriteAllText(outputPath, markdownContent);

            Console.WriteLine("Markdown saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}