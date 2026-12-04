// Parse HTML with HTMLDocument, extract only paragraph nodes, and convert those nodes to Markdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>First paragraph.</p><div><p>Second paragraph.</p></div><span>Not a paragraph.</span></body></html>";

            // Load the HTML into a document
            var sourceDoc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all paragraph elements
            Aspose.Html.Collections.NodeList paragraphs = sourceDoc.QuerySelectorAll("p");

            // Create a new document that will contain only the paragraphs
            var mdDoc = new Aspose.Html.HTMLDocument("<html><head></head><body></body></html>", "about:blank");
            Aspose.Html.Dom.Element body = mdDoc.Body;

            foreach (Aspose.Html.Dom.Node node in paragraphs)
            {
                // Import each paragraph node into the new document and append it to the body
                Aspose.Html.Dom.Node imported = mdDoc.ImportNode(node, true);
                body.AppendChild(imported);
            }

            // Convert the new document (containing only paragraphs) to Markdown
            var mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            string outputPath = "paragraphs.md";
            Aspose.Html.Converters.Converter.ConvertHTML(mdDoc, mdOptions, outputPath);

            // Read and display the generated Markdown
            string markdown = File.ReadAllText(outputPath);
            Console.WriteLine("Generated Markdown:");
            Console.WriteLine(markdown);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}