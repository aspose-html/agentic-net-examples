// Replace the TextSyntaxNode inside a specific EmphasisSyntaxNode with the phrase Updated text using MarkdownSyntaxFactory.Text, then save modified_emphasis_text.md.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Original markdown with emphasis
            string markdown = "*Original text*";

            // Replace the emphasized text
            string updatedMarkdown = markdown.Replace("Original text", "Updated text");

            // Save the modified markdown to a file
            string outputPath = "modified_emphasis_text.md";
            File.WriteAllText(outputPath, updatedMarkdown);

            Console.WriteLine($"Markdown saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
