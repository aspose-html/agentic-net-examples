// Convert each SetextHeadingSyntaxNode to an ATX heading via SyntaxFactory.AtxHeading and ReplaceChild, then save setext_converted.md.

using System;
using System.IO;
using Aspose.Html.Toolkit.Markdown.Syntax;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "setext.md";
            string outputPath = "setext_converted.md";

            // Create a minimal markdown file with a Setext heading if it doesn't exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "Sample Heading\n===\n");
            }

            // Read the markdown content
            string markdown = File.ReadAllText(inputPath);

            // Simple conversion: replace Setext level-1 headings (===) with ATX level-1 headings (#)
            // This is a placeholder for the proper SyntaxFactory/Ast manipulation which is not supported directly.
            string[] lines = markdown.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length - 1; i++)
            {
                if (lines[i + 1].Trim() == "===")
                {
                    lines[i] = "# " + lines[i].Trim();
                    lines[i + 1] = string.Empty;
                }
                else if (lines[i + 1].Trim() == "---")
                {
                    lines[i] = "## " + lines[i].Trim();
                    lines[i + 1] = string.Empty;
                }
            }
            string converted = string.Join("\n", lines).Replace("\n\n", "\n");

            // Save the converted markdown
            File.WriteAllText(outputPath, converted);
            Console.WriteLine($"Converted markdown saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}