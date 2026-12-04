// Replace Markdown image syntax with HTML img tags while preserving alt text and source attributes.

using System;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content with image syntax
            string markdown = @"# Sample Document

This is a paragraph with an image:

![Sample Image](https://example.com/image.png)

Another image with alt text:

![Another Image](images/photo.jpg)";

            // Replace markdown image syntax with HTML <img> tags
            string pattern = @"!\[(.*?)\]\((.*?)\)";
            string replacement = "<img alt=\"$1\" src=\"$2\" />";
            string replacedContent = Regex.Replace(markdown, pattern, replacement, RegexOptions.Singleline);

            // Wrap the replaced content in a basic HTML structure
            string htmlContent = $"<html><head><meta charset=\"utf-8\"/></head><body>{replacedContent}</body></html>";

            // Load the HTML content into an Aspose.HTML document
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Define output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

            // Save the document to a file
            document.Save(outputPath);

            Console.WriteLine($"HTML file generated successfully at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}