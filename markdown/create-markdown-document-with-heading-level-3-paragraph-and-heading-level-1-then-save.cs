// Create a markdown document with a heading level 3, a paragraph, and a heading level 1, then save.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define output directory and ensure it exists
            string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
            Directory.CreateDirectory(outputDir);

            // Define file paths
            string markdownPath = Path.Combine(outputDir, "sample.md");
            string htmlPath = Path.Combine(outputDir, "sample.html");

            // Create markdown content with heading level 3, a paragraph, and heading level 1
            string markdownContent = "### Sample Heading Level 3\n\nThis is a sample paragraph.\n\n# Sample Heading Level 1";

            // Write markdown content to file
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown file to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Save the resulting HTMLDocument as an HTML file
            document.Save(htmlPath);

            Console.WriteLine("Markdown file created at: " + markdownPath);
            Console.WriteLine("Converted HTML file saved at: " + htmlPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}