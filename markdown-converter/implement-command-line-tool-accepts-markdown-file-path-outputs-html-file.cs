// Implement a command‑line tool that accepts a Markdown file path and outputs an HTML file.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Determine source markdown file path
            string sourcePath;
            if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
            {
                sourcePath = args[0];
            }
            else
            {
                // Create a temporary markdown file with sample content
                sourcePath = Path.Combine(Path.GetTempPath(), "sample.md");
                if (!File.Exists(sourcePath))
                {
                    string sampleContent = "# Sample Markdown\r\n\r\nThis is a **test** markdown file.";
                    File.WriteAllText(sourcePath, sampleContent);
                }
            }

            // Ensure the source file exists
            if (!File.Exists(sourcePath))
            {
                Console.WriteLine($"Source markdown file not found: {sourcePath}");
                return;
            }

            // Determine output HTML file path
            string outputPath = Path.ChangeExtension(sourcePath, ".html");

            // Convert Markdown to HTML
            Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, outputPath);

            Console.WriteLine($"Conversion successful. HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}