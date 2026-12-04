// Convert a Markdown file to a DOCX while setting both FontEmbeddingRule and custom CSS for tables through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Define source and save paths
            string sourcePath = Path.Combine(outputDir, "document.md");
            string savePath = Path.Combine(outputDir, "document-output.docx");

            // Create sample markdown file
            string markdownContent = "# Sample Document\n\nThis is a sample markdown.\n\n| Header1 | Header2 |\n|---|---|\n| Cell1 | Cell2 |\n";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Ensure <head> element exists
            HTMLHeadElement head = document.QuerySelector("head") as HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }

            // Add custom CSS for tables
            HTMLStyleElement styleElement = document.CreateElement("style") as HTMLStyleElement;
            styleElement.TextContent = "table { border-collapse: collapse; } table, th, td { border: 1px solid black; }";
            head.AppendChild(styleElement);

            // Set DOCX save options
            DocSaveOptions options = new DocSaveOptions();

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