// Create a console application that reads HTML from standard input and writes Markdown to standard output.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content (replace with actual input as needed)
            string htmlContent = "<html><body><h1>Hello, World!</h1><p>This is a sample paragraph.</p></body></html>";
            string baseUri = "about:blank";

            // Configure Markdown save options
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();

            // Create a temporary file for the conversion output
            string tempPath = System.IO.Path.GetTempFileName();

            // Perform the conversion from HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, tempPath);

            // Read the generated Markdown text
            string markdown = System.IO.File.ReadAllText(tempPath);

            // Clean up the temporary file
            System.IO.File.Delete(tempPath);

            // Write Markdown to standard output
            Console.Out.WriteLine(markdown);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}