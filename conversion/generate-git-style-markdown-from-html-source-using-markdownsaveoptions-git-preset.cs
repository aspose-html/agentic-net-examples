// Generate Git-style Markdown from an HTML source by applying the MarkdownSaveOptions.Git preset.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><p>This is a sample.</p></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Define output Markdown file path
            string outputPath = "output.md";

            // Use the Git preset for Markdown conversion
            Aspose.Html.Saving.MarkdownSaveOptions options = Aspose.Html.Saving.MarkdownSaveOptions.Git;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);

            Console.WriteLine($"Markdown successfully saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}