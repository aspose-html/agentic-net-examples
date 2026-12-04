// Convert a Markdown file to a DOCX with FontEmbeddingRule set to embed all fonts from the system through an intermediate HTMLDocument.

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

            // Create a sample Markdown file
            string markdownContent = "# Sample Document\n\nThis is a **markdown** document converted to DOCX using Aspose.HTML.\n\n- Item 1\n- Item 2\n- Item 3\n";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown file to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set DOCX save options with full font embedding
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed. DOCX saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}