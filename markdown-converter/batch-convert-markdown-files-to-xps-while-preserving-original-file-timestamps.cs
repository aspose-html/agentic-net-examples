// Batch convert Markdown files to XPS while preserving original file timestamps in the output.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = "MarkdownFiles";
            string outputDir = "XpsOutput";

            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            // Create a sample markdown file if none exist
            if (Directory.GetFiles(inputDir, "*.md").Length == 0)
            {
                string samplePath = Path.Combine(inputDir, "sample.md");
                File.WriteAllText(samplePath, "# Sample Title\n\nThis is a sample markdown file.");
            }

            foreach (string sourcePath in Directory.GetFiles(inputDir, "*.md"))
            {
                string fileName = Path.GetFileNameWithoutExtension(sourcePath);
                string savePath = Path.Combine(outputDir, fileName + ".xps");

                using Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

                // Preserve original timestamps
                DateTime creationTime = File.GetCreationTime(sourcePath);
                DateTime lastWriteTime = File.GetLastWriteTime(sourcePath);
                DateTime lastAccessTime = File.GetLastAccessTime(sourcePath);

                File.SetCreationTime(savePath, creationTime);
                File.SetLastWriteTime(savePath, lastWriteTime);
                File.SetLastAccessTime(savePath, lastAccessTime);
            }

            Console.WriteLine("Batch conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}