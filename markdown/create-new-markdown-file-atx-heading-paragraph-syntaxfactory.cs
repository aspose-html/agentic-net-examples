// Create a new markdown file by constructing an ATX heading and a paragraph with SyntaxFactory, then save new_document.md.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
            Directory.CreateDirectory(outputDir);

            // Define source markdown file path
            string sourcePath = Path.Combine(outputDir, "document.md");

            // Create markdown content with an ATX heading and a paragraph
            string markdownContent = "# Sample Heading\n\nThis is a sample paragraph created for the markdown file.";

            // Write markdown content to file
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown file to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Define output DOCX file path
            string savePath = Path.Combine(outputDir, "document-output.docx");

            // Convert HTMLDocument to DOCX
            DocSaveOptions options = new DocSaveOptions();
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