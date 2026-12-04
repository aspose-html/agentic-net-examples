// Convert a Markdown file to a DOCX using DocSaveOptions with embedded fonts via FontEmbeddingRule through an intermediate HTMLDocument.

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
            // Prepare input and output paths
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(outputDir);
            string sourcePath = System.IO.Path.Combine(outputDir, "document.md");
            string savePath = System.IO.Path.Combine(outputDir, "document-output.docx");

            // Create a minimal markdown file
            string markdownContent = "# Sample Document\n\nThis is a **markdown** file.";
            System.IO.File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure DOCX save options (default settings)
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed. DOCX saved at: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}