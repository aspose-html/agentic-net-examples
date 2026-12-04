// Implement batch conversion of Markdown files to DOCX with individual DocSaveOptions for each file.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // List of markdown files to process
            List<string> markdownFiles = new List<string> { "doc1.md", "doc2.md", "doc3.md" };

            foreach (string fileName in markdownFiles)
            {
                // Define source path and create sample markdown file
                string sourcePath = Path.Combine(outputDir, fileName);
                string markdownContent = "# Sample Document\r\n\r\nThis is a sample markdown file named " + fileName + ".";
                File.WriteAllText(sourcePath, markdownContent);

                // Convert markdown to HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

                // Define output DOCX path
                string savePath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(fileName) + "-output.docx");

                // Create individual DocSaveOptions (default settings)
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

                // Convert HTMLDocument to DOCX
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

                Console.WriteLine($"Converted '{fileName}' to DOCX: {Path.GetFileName(savePath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}