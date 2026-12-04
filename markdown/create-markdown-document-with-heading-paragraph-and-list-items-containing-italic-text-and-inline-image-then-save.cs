// For a supplied Markdown document, create a document with heading, paragraph, and list where items contain italic text and an inline image, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
            Directory.CreateDirectory(outputDir);

            // Define source and destination paths
            string sourcePath = Path.Combine(outputDir, "document.md");
            string savePath = Path.Combine(outputDir, "document-output.docx");

            // Create Markdown content
            string markdownContent = "# Sample Document\n\nThis is a paragraph.\n\n- *Item 1* ![Image1](https://example.com/image1.png)\n- *Item 2* ![Image2](https://example.com/image2.png)";

            // Write Markdown file
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare DOCX save options
            var docOptions = new Aspose.Html.Saving.DocSaveOptions();

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, docOptions, savePath);

            Console.WriteLine("Conversion completed. DOCX saved at: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}