// Generate a word count statistic and embed it as a comment at the top of the document.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><p>Hello world! This is a test.</p></body></html>");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Compute word count from the visible text
            string text = document.Body?.TextContent ?? string.Empty;
            int wordCount = string.IsNullOrWhiteSpace(text)
                ? 0
                : text.Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;

            // Insert a comment with the word count at the top of the document
            Comment comment = document.CreateComment($"Word count: {wordCount}");
            document.InsertBefore(comment, document.FirstChild);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}' with word count comment.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}