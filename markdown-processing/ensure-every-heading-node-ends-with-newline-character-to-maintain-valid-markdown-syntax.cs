// Ensure every heading node ends with a newline character to maintain valid Markdown syntax.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<h1>Sample Heading</h1><p>This is a paragraph.</p>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var options = new Aspose.Html.Saving.MarkdownSaveOptions();
            string outputPath = "output.md";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}