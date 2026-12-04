// Save the updated Markdown document preserving the original file encoding and line ending style.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output Markdown file paths
            string inputPath = "sample.html";
            string outputPath = "output.md";

            // Read the original file bytes to detect encoding and line endings
            byte[] inputBytes = File.ReadAllBytes(inputPath);
            Encoding originalEncoding;
            using (var tempStream = new MemoryStream(inputBytes))
            using (var reader = new StreamReader(tempStream, true))
            {
                // Detect encoding from BOM or default to UTF8
                originalEncoding = reader.CurrentEncoding;
                // Read the whole content to analyze line endings
                string content = reader.ReadToEnd();
                // Determine line ending style
                string lineEnding = content.Contains("\r\n") ? "\r\n" : "\n";

                // Convert HTML to Markdown using Aspose.HTML
                Aspose.Html.Saving.MarkdownSaveOptions options = Aspose.Html.Saving.MarkdownSaveOptions.Git;
                Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);

                // Read the generated Markdown, normalize line endings, and rewrite with original encoding
                string markdown = File.ReadAllText(outputPath, Encoding.UTF8);
                // Normalize to LF then apply original line ending
                markdown = markdown.Replace("\r\n", "\n").Replace("\n", lineEnding);
                File.WriteAllText(outputPath, markdown, originalEncoding);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}