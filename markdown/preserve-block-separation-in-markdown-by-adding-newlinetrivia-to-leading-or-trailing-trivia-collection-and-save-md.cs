// Preserve block separation in a supplied Markdown document by adding NewLineTrivia through the appropriate leading or trailing trivia collection and save MD.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output markdown file paths
            string inputPath = "sample.md";
            string outputPath = "sample_processed.md";

            // Create a minimal sample markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleContent = "# Sample Title\r\n" +
                                       "This is a paragraph.\r\n" +
                                       "It has two lines.\r\n" +
                                       "## Subheading\r\n" +
                                       "- List item 1\r\n" +
                                       "- List item 2\r\n" +
                                       "Another paragraph.";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Read the original markdown content
            string markdown = File.ReadAllText(inputPath);

            // Preserve block separation by ensuring a blank line between non-empty lines
            string[] lines = markdown.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            var processedLines = new System.Collections.Generic.List<string>();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                processedLines.Add(line);

                // If the current line is not empty and the next line exists and is also not empty,
                // insert an empty line to separate the blocks.
                if (!string.IsNullOrWhiteSpace(line) &&
                    i + 1 < lines.Length &&
                    !string.IsNullOrWhiteSpace(lines[i + 1]))
                {
                    processedLines.Add(string.Empty);
                }
            }

            // Join the processed lines back into a single string
            string processedMarkdown = string.Join("\r\n", processedLines);

            // Save the processed markdown to the output file
            File.WriteAllText(outputPath, processedMarkdown);

            Console.WriteLine("Markdown processing completed. Output saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}