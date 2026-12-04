// Add support for converting Markdown files located in subfolders by recursively scanning directories during batch processing.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = @"InputMarkdown";
            string outputFolder = @"OutputHtml";

            // Ensure output root folder exists
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Get all markdown files recursively
            string[] markdownFiles = Directory.GetFiles(inputFolder, "*.md", SearchOption.AllDirectories);

            foreach (string markdownPath in markdownFiles)
            {
                // Compute relative path to preserve folder structure
                string relativePath = Path.GetRelativePath(inputFolder, markdownPath);
                string relativeDir = Path.GetDirectoryName(relativePath) ?? string.Empty;

                // Ensure corresponding output subfolder exists
                string outputSubFolder = Path.Combine(outputFolder, relativeDir);
                if (!Directory.Exists(outputSubFolder))
                    Directory.CreateDirectory(outputSubFolder);

                // Build output HTML file path
                string outputPath = Path.Combine(outputSubFolder, Path.GetFileNameWithoutExtension(markdownPath) + ".html");

                // Convert markdown to HTML
                Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath, outputPath);
                Console.WriteLine($"Converted: {markdownPath} -> {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}