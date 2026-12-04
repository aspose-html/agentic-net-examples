// Convert HTML to Markdown using the static method with string input and verify output matches expected result.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<h1>Hello World</h1><p>This is a test.</p>";
            string baseUri = "about:blank";
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            string tempPath = System.IO.Path.GetTempFileName();

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, tempPath);

            string markdown = System.IO.File.ReadAllText(tempPath);
            System.IO.File.Delete(tempPath);

            string expectedMarkdown = "# Hello World\n\nThis is a test.\n";

            if (markdown == expectedMarkdown)
            {
                Console.WriteLine("Conversion successful and output matches expected result.");
            }
            else
            {
                Console.WriteLine("Conversion completed but output does not match expected result.");
                Console.WriteLine("Expected:");
                Console.WriteLine(expectedMarkdown);
                Console.WriteLine("Actual:");
                Console.WriteLine(markdown);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}