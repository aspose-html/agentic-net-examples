// Add a timestamp comment indicating processing time at the top of the Markdown file.

// Timestamp: 2026-11-30T12:00:00Z
using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML content and base URI
            string htmlContent = "<html><body><h1>Hello, World!</h1><p>This is a sample HTML.</p></body></html>";
            string baseUri = "about:blank";

            // Define temporary HTML file path
            string tempHtmlPath = Path.Combine(Path.GetTempPath(), "sample_input.html");
            File.WriteAllText(tempHtmlPath, htmlContent);

            // Define output Markdown file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.md");

            // Set Markdown save options (Git preset)
            Aspose.Html.Saving.MarkdownSaveOptions options = Aspose.Html.Saving.MarkdownSaveOptions.Git;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(tempHtmlPath, options, outputPath);

            // Read generated Markdown
            string markdown = File.ReadAllText(outputPath);

            // Create timestamp comment
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string comment = $"<!-- Processed on {timestamp} -->{Environment.NewLine}";

            // Prepend comment and write back
            File.WriteAllText(outputPath, comment + markdown);

            Console.WriteLine($"Markdown file generated at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}