// Replace all EmphasisSyntaxNode instances with strong emphasis by creating new Emphasis nodes using MarkdownSyntaxFactory and save to strong_emphasis.md.

using System;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content with emphasis (single asterisks)
            string markdownContent = "This is a *sample* markdown text with *emphasis* nodes.";

            // Replace single asterisk emphasis with double asterisk strong emphasis
            // This simple regex replaces *text* with **text**
            string strongEmphasisContent = Regex.Replace(
                markdownContent,
                @"\*(.+?)\*",
                @"**$1**",
                RegexOptions.None);

            // Define output path
            string outputPath = "strong_emphasis.md";

            // Save the modified markdown to file
            File.WriteAllText(outputPath, strongEmphasisContent);

            Console.WriteLine("Original Markdown:");
            Console.WriteLine(markdownContent);
            Console.WriteLine();
            Console.WriteLine("Modified Markdown with strong emphasis:");
            Console.WriteLine(strongEmphasisContent);
            Console.WriteLine();
            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}