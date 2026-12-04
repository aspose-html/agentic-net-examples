// Convert a Markdown file to a DOCX using DocSaveOptions with HorizontalResolution set to 150 DPI through an intermediate HTMLDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = System.IO.Path.Combine(Environment.CurrentDirectory, "Output");
            System.IO.Directory.CreateDirectory(outputDir);

            // Create a sample Markdown file
            string sourcePath = System.IO.Path.Combine(outputDir, "sample.md");
            string markdownContent = "# Hello World\nThis is a sample markdown file.";
            System.IO.File.WriteAllText(sourcePath, markdownContent);

            // Define the DOCX output path
            string savePath = System.IO.Path.Combine(outputDir, "sample.docx");

            // Convert Markdown to HTMLDocument
            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Configure DOCX save options with 150 DPI resolution
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.HorizontalResolution = 150;
                options.VerticalResolution = 150;

                // Convert HTMLDocument to DOCX
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            }

            Console.WriteLine($"Markdown successfully converted to DOCX at: {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}