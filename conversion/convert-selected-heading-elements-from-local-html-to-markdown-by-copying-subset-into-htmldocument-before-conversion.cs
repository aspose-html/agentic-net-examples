// Convert only selected heading elements from supplied local HTML to Markdown by copying that subset into an HTMLDocument before conversion.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputMarkdownPath = "headings.md";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Title</h1><p>Paragraph.</p><h2>Subtitle</h2><div><h3>Section</h3></div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the source HTML document
            var sourceDoc = new Aspose.Html.HTMLDocument(inputPath);

            // Create a new empty HTML document to hold selected headings
            string emptyHtml = "<!DOCTYPE html><html><head></head><body></body></html>";
            var newDoc = new Aspose.Html.HTMLDocument(emptyHtml, "about:blank");

            // Select all heading elements (h1–h6) from the source document
            var headings = sourceDoc.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            // Import each heading into the new document
            foreach (Aspose.Html.Dom.Node node in headings)
            {
                var imported = newDoc.ImportNode(node, true);
                newDoc.Body.AppendChild(imported);
            }

            // Convert the new document (containing only headings) to Markdown
            var mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(newDoc, mdOptions, outputMarkdownPath);

            // Read and display the resulting Markdown
            string markdown = File.ReadAllText(outputMarkdownPath);
            Console.WriteLine("Extracted Markdown:");
            Console.WriteLine(markdown);
            Console.WriteLine();

            // Display the HTML that was converted
            Console.WriteLine("Generated HTML containing selected headings:");
            Console.WriteLine(newDoc.DocumentElement.OuterHTML);
            Console.WriteLine();

            Console.WriteLine("Conversion completed. Markdown saved at " + outputMarkdownPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}