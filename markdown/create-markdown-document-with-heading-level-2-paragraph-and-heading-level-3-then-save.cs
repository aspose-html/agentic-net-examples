// Create a markdown document with a heading level 2, a paragraph, and a heading level 3, then save.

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
            // Define output directory and ensure it exists
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Define markdown file path
            string markdownPath = Path.Combine(outputDir, "sample.md");

            // Create markdown content with H2, paragraph, and H3
            string markdownContent = "## Sample Heading Level 2\n\nThis is a paragraph.\n\n### Sample Heading Level 3";

            // Write markdown content to file
            File.WriteAllText(markdownPath, markdownContent);
            Console.WriteLine("Markdown file created at: " + markdownPath);

            // Convert the markdown file to an HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Save the resulting HTML to a file
            string htmlPath = Path.Combine(outputDir, "sample.html");
            document.Save(htmlPath);
            Console.WriteLine("Converted HTML saved at: " + htmlPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}