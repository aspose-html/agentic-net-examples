// Convert tabs to spaces within code blocks to maintain consistent formatting across editors.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string savePath = "output.md";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath,
                    "<!DOCTYPE html><html><body><h1>Hello World</h1><p>This is a sample.</p></body></html>");
            }

            Aspose.Html.Saving.MarkdownSaveOptions options = Aspose.Html.Saving.MarkdownSaveOptions.Git;
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, savePath);

            System.Console.WriteLine("Conversion completed. Markdown saved to " + savePath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}