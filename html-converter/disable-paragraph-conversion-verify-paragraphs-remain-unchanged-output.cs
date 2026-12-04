// Disable paragraph conversion in MarkdownSaveOptions and verify that paragraphs remain unchanged in the output.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML content
            string htmlContent = "<html><body><p>This is a paragraph.</p></body></html>";
            string htmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            File.WriteAllText(htmlPath, htmlContent);

            // Output Markdown file path
            string markdownPath = Path.Combine(Path.GetTempPath(), "output.md");

            // Configure MarkdownSaveOptions without AutomaticParagraph feature
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link; // Disable AutomaticParagraph

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            // Read and display the resulting Markdown
            string markdown = File.ReadAllText(markdownPath);
            Console.WriteLine("Generated Markdown:");
            Console.WriteLine(markdown);

            // Simple verification: ensure the paragraph text appears unchanged
            if (markdown.Contains("This is a paragraph."))
            {
                Console.WriteLine("Verification passed: paragraph text is present.");
            }
            else
            {
                Console.WriteLine("Verification failed: paragraph text is missing.");
            }

            // Clean up temporary files
            File.Delete(htmlPath);
            File.Delete(markdownPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}