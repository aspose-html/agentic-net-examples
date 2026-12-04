// Create a console application that watches a directory and converts new Markdown files to JPEG automatically.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output folders
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "MarkdownInput");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "JpegOutput");

            // Ensure directories exist
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create a sample markdown file (if none exists)
            string samplePath = Path.Combine(inputFolder, "sample.md");
            if (!File.Exists(samplePath))
            {
                string sampleContent = "# Sample Markdown\n\nThis is a **test** markdown file.";
                File.WriteAllText(samplePath, sampleContent);
            }

            // Track processed files
            HashSet<string> processedFiles = new HashSet<string>();

            // Poll a fixed number of times
            for (int i = 0; i < 5; i++)
            {
                foreach (string mdPath in Directory.GetFiles(inputFolder, "*.md"))
                {
                    if (processedFiles.Contains(mdPath))
                        continue;

                    // Convert Markdown to HTMLDocument
                    Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(mdPath);

                    // Prepare image save options
                    ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);

                    // Determine output JPEG path
                    string outputPath = Path.Combine(outputFolder,
                        Path.GetFileNameWithoutExtension(mdPath) + ".jpg");

                    // Convert HTMLDocument to JPEG
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                    // Mark as processed
                    processedFiles.Add(mdPath);

                    Console.WriteLine($"Converted '{mdPath}' to JPEG at '{outputPath}'.");
                }

                // Wait before next poll
                Thread.Sleep(200);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}