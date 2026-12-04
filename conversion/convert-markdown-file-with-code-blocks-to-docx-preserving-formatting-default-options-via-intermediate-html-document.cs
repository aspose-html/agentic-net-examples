// Convert a Markdown file containing code blocks to a DOCX preserving formatting with default options through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define output directory and file paths
            string outputDir = Directory.GetCurrentDirectory();
            string sourcePath = Path.Combine(outputDir, "document.md");
            string savePath = Path.Combine(outputDir, "document-output.docx");

            // Create sample Markdown content
            string markdownContent = "# Sample Document\n\nThis is a **markdown** file with a code block:\n\n```csharp\nConsole.WriteLine(\"Hello, World!\");\n```\n";

            // Write the Markdown content to a file
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown file to HTMLDocument
            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Convert HTMLDocument to DOCX with default options
                Aspose.Html.Converters.Converter.ConvertHTML(document, new Aspose.Html.Saving.DocSaveOptions(), savePath);
            }

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("Markdown file: " + sourcePath);
            Console.WriteLine("DOCX output: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}