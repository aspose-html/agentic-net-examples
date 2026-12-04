// Convert a Markdown file to a DOCX using DocSaveOptions with both resolutions set to 150 DPI through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.md";
            string savePath = "output.docx";

            // Create a minimal Markdown file
            string markdownContent = "# Sample Title\n\nThis is a sample markdown document.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure DocSaveOptions with 150 DPI resolution
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}