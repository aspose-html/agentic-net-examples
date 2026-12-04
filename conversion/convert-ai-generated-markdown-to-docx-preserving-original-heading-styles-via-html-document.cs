// Convert AI-generated Markdown to DOCX while preserving original heading styles via HTML conversion through an intermediate HTMLDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = System.IO.Path.Combine(System.Environment.CurrentDirectory, "Output");
            System.IO.Directory.CreateDirectory(outputDir);

            // Create sample Markdown file
            string sourcePath = System.IO.Path.Combine(outputDir, "document.md");
            string markdownContent = "# Sample Title\n\n## Section Heading\n\nThis is a paragraph with **bold** text.";
            System.IO.File.WriteAllText(sourcePath, markdownContent, System.Text.Encoding.UTF8);

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Convert HTMLDocument to DOCX
            string savePath = System.IO.Path.Combine(outputDir, "document-output.docx");
            Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, saveOptions, savePath);

            Console.WriteLine("Conversion completed. DOCX saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}