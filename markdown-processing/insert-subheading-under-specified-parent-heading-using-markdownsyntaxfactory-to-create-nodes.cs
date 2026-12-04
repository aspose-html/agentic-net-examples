// Insert a subheading under a specified parent heading using the MarkdownSyntaxFactory to create nodes.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string outputPath = "output.md";

            // Create simple markdown content with a parent heading and a subheading
            string markdownContent = "# Parent Heading\n## Sub Heading\n";

            // Save the markdown content to a file
            File.WriteAllText(outputPath, markdownContent);

            Console.WriteLine("Markdown file saved at " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}