// Load an HTML file and convert it to Markdown using Converter.ConvertHTML with MarkdownSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string markdownPath = "output.md";

            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<html><body><h1>Hello World</h1><p>This is a sample.</p></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            Console.WriteLine("Conversion completed. Markdown saved to " + markdownPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}