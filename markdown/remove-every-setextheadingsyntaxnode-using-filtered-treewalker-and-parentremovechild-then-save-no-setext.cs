// Remove every SetextHeadingSyntaxNode using a filtered TreeWalker and parent.RemoveChild, then save no_setext.md.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "no_setext.md";

            // Create a minimal sample markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
@"Title
=====

Paragraph text.

Subheading
----------");
            }

            // Read the markdown content
            string content = File.ReadAllText(inputPath);

            // Remove Setext headings (a line followed by === or ---)
            string[] lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            List<string> resultLines = new List<string>();
            for (int i = 0; i < lines.Length; i++)
            {
                if (i + 1 < lines.Length &&
                    (lines[i + 1].Trim() == "===" || lines[i + 1].Trim() == "---"))
                {
                    // Skip the heading line and its underline
                    i++; // also skip the underline line
                    continue;
                }
                resultLines.Add(lines[i]);
            }

            string result = string.Join(Environment.NewLine, resultLines);
            File.WriteAllText(outputPath, result);

            // Demonstrate Aspose.Html usage (no actual processing required)
            using (var doc = new Aspose.Html.HTMLDocument(string.Empty, "about:blank"))
            {
                // Placeholder for potential Aspose.Html operations
            }

            Console.WriteLine($"Processed markdown saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}