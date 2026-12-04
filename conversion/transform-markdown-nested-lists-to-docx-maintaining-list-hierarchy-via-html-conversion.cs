// Transform Markdown with nested lists into a DOCX file, maintaining list hierarchy through HTML conversion.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Define source markdown file path
            string sourcePath = Path.Combine(outputDir, "document.md");

            // Create sample markdown content with nested lists
            string markdownContent = "# Sample Document\n\n- Item 1\n  - Subitem 1.1\n  - Subitem 1.2\n    - Subsubitem 1.2.1\n- Item 2\n";

            // Write markdown content to file
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown file to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Define output DOCX file path
            string savePath = Path.Combine(outputDir, "document-output.docx");

            // Convert HTMLDocument to DOCX
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Markdown file: {sourcePath}");
            Console.WriteLine($"DOCX file: {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}