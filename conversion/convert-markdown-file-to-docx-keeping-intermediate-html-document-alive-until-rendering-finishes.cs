// Convert a Markdown file to a DOCX keeping the intermediate HTMLDocument alive until rendering finishes.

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
            string outputDir = "Output";
            Directory.CreateDirectory(outputDir);

            // Create a sample Markdown file
            string sourcePath = Path.Combine(outputDir, "document.md");
            string markdownContent = "# Sample Title\n\nThis is a sample markdown document.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown to HTMLDocument (intermediate)
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Convert HTMLDocument to DOCX
            string savePath = Path.Combine(outputDir, "document-output.docx");
            DocSaveOptions options = new DocSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed. DOCX saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}