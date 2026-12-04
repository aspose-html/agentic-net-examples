// Generate a DOCX document from Markdown by converting to HTML then applying DocSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Define source markdown file path
            string sourcePath = Path.Combine(outputDir, "document.md");

            // Create sample markdown content
            string markdownContent = "# Sample Document\n\nThis is a **markdown** document converted to DOCX using Aspose.HTML.";

            // Write markdown content to file
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown file to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Define save path for DOCX
            string savePath = Path.Combine(outputDir, "document-output.docx");

            // Create DocSaveOptions with default settings
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("Markdown file: " + sourcePath);
            Console.WriteLine("DOCX output: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}