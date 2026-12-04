// Convert a Markdown file to a DOCX using DocSaveOptions with VerticalResolution set to 150 DPI through an intermediate HTMLDocument.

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
            // Define input and output paths
            string sourcePath = "sample.md";
            string outputPath = "output.docx";

            // Create a minimal Markdown file
            string markdownContent = "# Sample Title\n\nThis is a sample markdown content.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown file to an intermediate HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure DOCX save options with vertical resolution set to 150 DPI
            DocSaveOptions options = new DocSaveOptions();
            options.VerticalResolution = 150;

            // Convert the HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}