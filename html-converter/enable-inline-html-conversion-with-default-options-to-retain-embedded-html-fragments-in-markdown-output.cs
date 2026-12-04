// Enable inline HTML conversion together with default options to retain embedded HTML fragments in the Markdown output.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "input.html";
            string savePath = "output.md";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath,
                    "<html><body><h1>Sample Title</h1><p>This is a paragraph with <strong>bold</strong> text and an <span style=\"color:red;\">inline HTML</span> fragment.</p></body></html>");
            }

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, savePath);

            Console.WriteLine("Conversion completed. Markdown saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}