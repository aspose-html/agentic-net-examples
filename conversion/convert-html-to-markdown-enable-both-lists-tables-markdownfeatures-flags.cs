// Convert HTML to Markdown while converting both lists and tables by enabling the respective MarkdownFeatures flags.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlPath = "input.html";
            string savePath = "output.md";

            // Create sample HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Title</h1><ul><li>Item 1</li><li>Item 2</li></ul><table><tr><th>Header</th></tr><tr><td>Cell</td></tr></table></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.List | Aspose.Html.Saving.MarkdownFeatures.Table;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, savePath);

            Console.WriteLine("Conversion completed. Markdown saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}