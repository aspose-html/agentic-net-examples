// Convert supplied Markdown to DOCX through an intermediate HTMLDocument with DocSaveOptions.FontEmbeddingRule set to Full and Css.MediaType set to Print.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define output directory and ensure it exists
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(outputDir);

            // Create sample markdown file
            string sourcePath = System.IO.Path.Combine(outputDir, "sample.md");
            string markdownContent = "# Sample Title\n\nThis is a **markdown** document.";
            System.IO.File.WriteAllText(sourcePath, markdownContent);

            // Define output DOCX path
            string savePath = System.IO.Path.Combine(outputDir, "sample.docx");

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure DocSaveOptions
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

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