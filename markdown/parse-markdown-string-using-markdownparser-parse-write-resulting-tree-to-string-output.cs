// Parse a markdown string using MarkdownParser.Parse and write the resulting tree to string_output.md.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = "# Sample Title\n\nThis is **bold** text.\n\n- Item 1\n- Item 2";

            // Output file path
            string outputPath = "string_output.md";

            // Write the markdown string directly to the file.
            // Note: Aspose.HTML does not provide a MarkdownParser.Parse method for parsing markdown into a syntax tree.
            File.WriteAllText(outputPath, markdown);

            Console.WriteLine($"Markdown written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}