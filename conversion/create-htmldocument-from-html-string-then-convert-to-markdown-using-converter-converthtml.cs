// Create an HTMLDocument from a string containing HTML, then convert it to Markdown using Converter.ConvertHTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello</h1><p>World</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var options = new Aspose.Html.Saving.MarkdownSaveOptions();
            string outputPath = "output.md";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
            string markdown = System.IO.File.ReadAllText(outputPath);
            Console.WriteLine("Markdown content:");
            Console.WriteLine(markdown);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}