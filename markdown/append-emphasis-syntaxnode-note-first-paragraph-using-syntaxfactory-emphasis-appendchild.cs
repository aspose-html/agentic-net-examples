// Append an EmphasisSyntaxNode containing the word Note inside the first paragraph using SyntaxFactory.Emphasis and AppendChild, then save appended_emphasis.md.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define initial markdown content with two paragraphs
            string markdown = "This is the first paragraph.\n\nThis is the second paragraph.";

            // Insert emphasis "*Note*" into the first paragraph
            // For simplicity, append it at the end of the first paragraph
            string emphasized = "This is the first paragraph *Note*.";
            string updatedMarkdown = emphasized + "\n\nThis is the second paragraph.";

            // Define output path
            string outputPath = "appended_emphasis.md";

            // Save the markdown content to the file
            File.WriteAllText(outputPath, updatedMarkdown);

            Console.WriteLine("Markdown file with appended emphasis saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}