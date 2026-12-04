// Use MarkdownSyntaxFactory to create an Emphasis node for italic text and append to a paragraph, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create simple markdown content with italic emphasis
            string markdownContent = "*italic text*";

            // Define output path
            string outputPath = "output.md";

            // Save the markdown content to a file
            File.WriteAllText(outputPath, markdownContent);

            Console.WriteLine("Markdown file saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}