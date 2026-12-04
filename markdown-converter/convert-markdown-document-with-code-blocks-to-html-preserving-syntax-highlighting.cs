// Convert a Markdown document containing code blocks to an HTML file preserving syntax highlighting.

using System;
using System.IO;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Create a sample Markdown file with a code block
            string sourcePath = "sample.md";
            string markdownContent = "# Sample Markdown\n\n```csharp\nConsole.WriteLine(\"Hello, World!\");\n```\n";
            File.WriteAllText(sourcePath, markdownContent);

            // Define the output HTML file path
            string outputPath = "output.html";

            // Convert Markdown to HTML
            Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, outputPath);

            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}