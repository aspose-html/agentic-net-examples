// Generate a table of contents by walking AtxHeadingSyntaxNode nodes, extracting text, and writing a markdown list to toc.md.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = @"
# Title
## Section 1
### Subsection 1.1
## Section 2
### Subsection 2.1
#### Subsubsection 2.1.1
";

            // Convert markdown to HTMLDocument
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                var htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Select all heading elements (h1-h6)
                var headings = htmlDoc.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                var tocBuilder = new StringBuilder();

                for (int i = 0; i < headings.Length; i++)
                {
                    var heading = headings[i] as Aspose.Html.HTMLElement;
                    if (heading != null)
                    {
                        // Extract heading text
                        string text = heading.TextContent.Trim();

                        // Determine heading level from tag name (h1 -> 1, etc.)
                        int level = 1;
                        string tag = heading.TagName.ToLowerInvariant();
                        if (tag.Length == 2 && tag[0] == 'h' && char.IsDigit(tag[1]))
                        {
                            level = tag[1] - '0';
                        }

                        // Indent based on level (optional)
                        string indent = new string(' ', (level - 1) * 2);
                        tocBuilder.AppendLine($"{indent}- {text}");
                    }
                }

                // Write TOC to file
                string tocPath = "toc.md";
                File.WriteAllText(tocPath, tocBuilder.ToString());

                Console.WriteLine($"Table of contents generated at '{tocPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}