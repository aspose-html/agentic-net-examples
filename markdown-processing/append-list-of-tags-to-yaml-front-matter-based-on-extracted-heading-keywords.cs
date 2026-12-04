// Append a list of tags to the YAML front‑matter based on extracted heading keywords.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputHtml";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                // Load HTML document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
                var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                // Collect keywords from headings
                HashSet<string> tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)headings[i];
                    string text = element.TextContent ?? string.Empty;
                    string[] words = text.Split(new char[] { ' ', '\t', '\r', '\n', ',', '.', ';', ':', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string w in words)
                    {
                        string word = w.Trim().ToLowerInvariant();
                        if (word.Length > 2)
                            tags.Add(word);
                    }
                }

                // Read original file content
                string content = File.ReadAllText(htmlPath);
                string newContent;

                // Locate YAML front‑matter (--- ... ---)
                int startIdx = content.IndexOf("---");
                if (startIdx == 0)
                {
                    int endIdx = content.IndexOf("---", startIdx + 3);
                    if (endIdx != -1)
                    {
                        // Extract existing front‑matter block
                        string frontMatterBlock = content.Substring(startIdx, endIdx - startIdx + 3);
                        string[] lines = frontMatterBlock.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine("---");
                        // Preserve existing lines except the closing marker
                        for (int i = 1; i < lines.Length - 1; i++)
                        {
                            sb.AppendLine(lines[i]);
                        }
                        // Append tags list
                        sb.AppendLine("tags:");
                        foreach (string tag in tags)
                        {
                            sb.AppendLine($"  - {tag}");
                        }
                        sb.AppendLine("---");

                        // Append the rest of the file after the original closing marker
                        string remainder = content.Substring(endIdx + 3);
                        sb.Append(remainder);
                        newContent = sb.ToString();
                    }
                    else
                    {
                        // No closing marker; treat whole file as body
                        newContent = BuildContentWithFrontMatter(content, tags);
                    }
                }
                else
                {
                    // No front‑matter; prepend one
                    newContent = BuildContentWithFrontMatter(content, tags);
                }

                // Write modified file to output folder
                string outputPath = Path.Combine(outputFolder, Path.GetFileName(htmlPath));
                File.WriteAllText(outputPath, newContent);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static string BuildContentWithFrontMatter(string body, HashSet<string> tags)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("---");
        sb.AppendLine("tags:");
        foreach (string tag in tags)
        {
            sb.AppendLine($"  - {tag}");
        }
        sb.AppendLine("---");
        sb.Append(body);
        return sb.ToString();
    }
}