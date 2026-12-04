// Perform batch heading updates across multiple Markdown files in a folder using a shared configuration.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputMarkdown";
            string outputFolder = "OutputMarkdown";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Shared configuration (security settings)
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Markdown save options with desired features
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            // Process each markdown file in the input folder
            foreach (string mdPath in Directory.GetFiles(inputFolder, "*.md"))
            {
                // Convert markdown to an HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(mdPath);

                // Select all heading elements
                Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                // Update each heading's text
                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)headings[i];
                    element.TextContent = "Updated: " + element.TextContent;
                }

                // Determine output markdown file path
                string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(mdPath) + ".md");

                // Convert the modified HTMLDocument back to markdown
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine("Batch heading update completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}