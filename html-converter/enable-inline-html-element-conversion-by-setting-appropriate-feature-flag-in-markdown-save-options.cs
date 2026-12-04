// Enable inline HTML element conversion by setting the appropriate feature flag in MarkdownSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><h1>Title</h1><p>This is a <strong>sample</strong> paragraph with <span style=\"color:red;\">inline HTML</span>.</p></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Output Markdown file path
            string savePath = "output.md";

            // Configure Markdown conversion options with supported features
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link |
                               Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, savePath);

            Console.WriteLine("Conversion completed. Markdown saved at " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}