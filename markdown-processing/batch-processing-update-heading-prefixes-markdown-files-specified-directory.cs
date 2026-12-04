// Perform batch processing to update heading prefixes across all Markdown files in a specified directory.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputMarkdown";
            string outputFolder = "OutputMarkdown";

            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);

            foreach (string mdPath in System.IO.Directory.GetFiles(inputFolder, "*.md"))
            {
                // Convert Markdown file to HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(mdPath);

                // Select all heading elements
                var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)headings[i];
                    string original = element.TextContent.Trim();
                    element.TextContent = $"Section {i + 1}: {original}";
                }

                // Save the modified document back to Markdown
                string outputPath = System.IO.Path.Combine(outputFolder, System.IO.Path.GetFileName(mdPath));
                Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            System.Console.WriteLine("Processing completed successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}