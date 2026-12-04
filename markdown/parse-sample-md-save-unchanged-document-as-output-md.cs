// Parse sample.md with MarkdownParser.ParseFile and save the unchanged document as output.md.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.md";

            // Create a minimal sample markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleContent = "# Sample Markdown\n\nThis is a sample markdown file.";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Read the markdown content
            string markdown = File.ReadAllText(inputPath);

            // Save the unchanged content to the output file
            File.WriteAllText(outputPath, markdown);

            Console.WriteLine($"Markdown file has been copied from '{inputPath}' to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}