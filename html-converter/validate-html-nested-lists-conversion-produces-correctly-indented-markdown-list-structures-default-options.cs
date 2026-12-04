// Validate that converting HTML with nested lists produces correctly indented Markdown list structures using default options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML with nested lists
            string htmlPath = "sample.html";
            string markdownPath = "output.md";

            string htmlContent = @"
<!DOCTYPE html>
<html>
<head><title>Nested List Test</title></head>
<body>
<ul>
    <li>Item 1
        <ul>
            <li>Subitem 1</li>
            <li>Subitem 2</li>
        </ul>
    </li>
    <li>Item 2</li>
</ul>
</body>
</html>";

            File.WriteAllText(htmlPath, htmlContent);

            // Convert HTML to Markdown using default options
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            // Read the generated Markdown
            string markdown = File.ReadAllText(markdownPath);

            // Simple validation of indentation for nested list
            bool hasTopLevel = markdown.Contains("- Item 1") && markdown.Contains("- Item 2");
            bool hasNested = markdown.Contains("  - Subitem 1") && markdown.Contains("  - Subitem 2");

            if (hasTopLevel && hasNested)
            {
                Console.WriteLine("Markdown conversion succeeded with correct indentation.");
            }
            else
            {
                Console.WriteLine("Markdown conversion failed or indentation is incorrect.");
                Console.WriteLine("Generated Markdown:");
                Console.WriteLine(markdown);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}