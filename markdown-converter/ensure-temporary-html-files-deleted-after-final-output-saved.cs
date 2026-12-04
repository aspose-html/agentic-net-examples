// Ensure that temporary HTML files created during conversion are deleted after the final output is saved.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello World</h1><p>This is a sample.</p></body></html>";
            string baseUri = "about:blank";

            // Options for Markdown conversion
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();

            // Temporary file for conversion output
            string tempPath = Path.GetTempFileName();

            // Convert HTML to Markdown, output to temporary file
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, tempPath);

            // Read the generated Markdown
            string markdown = File.ReadAllText(tempPath);

            // Define final output path
            string outputPath = "output.md";

            // Save Markdown to final file
            File.WriteAllText(outputPath, markdown);

            // Delete temporary file
            File.Delete(tempPath);

            Console.WriteLine($"Markdown saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}