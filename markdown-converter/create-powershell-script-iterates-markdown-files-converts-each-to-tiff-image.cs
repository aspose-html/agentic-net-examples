// Create a PowerShell script that iterates over Markdown files and converts each to a TIFF image.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define the folder containing markdown files
            string inputFolder = "MarkdownFiles";
            Directory.CreateDirectory(inputFolder);

            // Create a sample markdown file if none exist
            string[] existingFiles = Directory.GetFiles(inputFolder, "*.md");
            if (existingFiles.Length == 0)
            {
                string samplePath = Path.Combine(inputFolder, "sample.md");
                string sampleContent = "# Sample Markdown\r\n\r\nThis is a *test* markdown file.";
                File.WriteAllText(samplePath, sampleContent);
                existingFiles = new[] { samplePath };
            }

            // Process each markdown file
            foreach (string sourcePath in existingFiles)
            {
                string savePath = Path.ChangeExtension(sourcePath, ".tiff");

                using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
                }

                Console.WriteLine($"Converted '{Path.GetFileName(sourcePath)}' to TIFF: '{Path.GetFileName(savePath)}'");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}