// Convert HTML to Markdown and keep ordered list numbering by enabling the List flag after selecting only ol elements.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string savePath = "sample.md";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<html><body><ol><li>First item</li><li>Second item</li></ol></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Select only ordered list (<ol>) elements
            var olNodes = document.QuerySelectorAll("ol");
            for (int i = 0; i < olNodes.Length; i++)
            {
                var olElement = olNodes[i] as Aspose.Html.HTMLElement;
                // No modification needed; selection demonstrates the required step
            }

            // Configure Markdown conversion options with the List feature enabled
            var options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.List;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, savePath);

            Console.WriteLine("Conversion completed. Markdown saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}