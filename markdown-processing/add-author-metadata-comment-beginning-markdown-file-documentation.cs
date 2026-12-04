// Add an author metadata comment at the beginning of the Markdown file for documentation purposes.

// Author: Example Author
using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Define source and destination paths
            string sourcePath = Path.Combine(outputDir, "document.md");
            string savePath = Path.Combine(outputDir, "document-output.docx");

            // Markdown content with author metadata comment
            string markdownContent = "<!-- Author: Example Author -->\n# Sample Document\n\nThis is a test markdown file.";

            // Write markdown content to file
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown file to HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Create DocSaveOptions with default settings
            Aspose.Html.Saving.DocSaveOptions docOptions = new Aspose.Html.Saving.DocSaveOptions();

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, docOptions, savePath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Markdown file: {sourcePath}");
            Console.WriteLine($"DOCX output: {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}