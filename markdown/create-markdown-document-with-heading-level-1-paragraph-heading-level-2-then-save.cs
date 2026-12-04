// Create a markdown document with a heading level 1, a paragraph, and a heading level 2, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "sample.md";
            string markdownContent = "# Heading 1\n\nThis is a paragraph.\n\n## Heading 2";
            File.WriteAllText(outputPath, markdownContent);
            Console.WriteLine("Markdown file saved at " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}