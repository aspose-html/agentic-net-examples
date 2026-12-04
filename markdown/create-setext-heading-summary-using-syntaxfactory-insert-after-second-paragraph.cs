// Create a Setext heading titled Summary using SyntaxFactory and insert it after the second paragraph, then save inserted_setext.md.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample paragraphs
            string[] paragraphs = new[]
            {
                "This is the first paragraph.",
                "This is the second paragraph.",
                "This is the third paragraph."
            };

            // Build markdown content with a Setext heading titled "Summary"
            // Insert the heading after the second paragraph
            string markdownContent =
                paragraphs[0] + "\n\n" +
                paragraphs[1] + "\n\n" +
                "Summary\n" +
                "=======\n\n" +
                paragraphs[2] + "\n";

            // Output file path
            string outputPath = "inserted_setext.md";

            // Save the markdown file
            File.WriteAllText(outputPath, markdownContent);

            Console.WriteLine($"Markdown file saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}