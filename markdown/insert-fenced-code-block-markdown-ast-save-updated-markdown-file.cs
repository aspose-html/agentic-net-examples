// Insert a fenced code block into a Markdown AST and save the updated Markdown file.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown file
            string markdownPath = "sample.md";
            if (!File.Exists(markdownPath))
            {
                string initialContent = "# Sample Document\n\nThis is a sample markdown file.\n";
                File.WriteAllText(markdownPath, initialContent);
            }

            // HTML representation of a fenced C# code block
            string htmlContent = "<pre><code class=\"language-csharp\">Console.WriteLine(\"Hello, World!\");</code></pre>";
            string baseUri = "about:blank";

            // Convert HTML to Markdown using Aspose.HTML
            MarkdownSaveOptions options = new MarkdownSaveOptions();
            string tempPath = Path.GetTempFileName();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, tempPath);
            string markdownCodeBlock = File.ReadAllText(tempPath);
            File.Delete(tempPath);

            // Read existing markdown
            string markdown = File.ReadAllText(markdownPath);

            // Insert the fenced code block after the first line
            int insertPos = markdown.IndexOf('\n');
            if (insertPos >= 0)
                insertPos += 1; // after the newline
            else
                insertPos = markdown.Length;

            string updatedMarkdown = markdown.Insert(insertPos, markdownCodeBlock + "\n");

            // Save the updated markdown file
            string outputPath = "updated.md";
            File.WriteAllText(outputPath, updatedMarkdown);

            Console.WriteLine($"Updated markdown saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}