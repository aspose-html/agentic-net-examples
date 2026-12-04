// Read a Markdown file into a stream, convert to HTML, and save the output to a target folder.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.md");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "output.html");

            // Ensure sample markdown file exists
            if (!File.Exists(sourcePath))
            {
                string sampleMarkdown = "# Sample Title\n\nThis is a sample markdown.";
                File.WriteAllText(sourcePath, sampleMarkdown);
            }

            // Convert markdown to HTML
            using (FileStream markdownStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
            using (HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank"))
            {
                // Save the resulting HTML
                document.Save(outputPath);
            }

            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}