// Convert only selected paragraph and list elements from supplied local HTML to Markdown by copying that subset into an HTMLDocument before conversion.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "output.md";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleContent = @"<html><head><title>Sample</title></head><body>
<p>First paragraph.</p>
<div>Some div content.</div>
<ul><li>List item 1</li><li>List item 2</li></ul>
<p>Second paragraph.</p>
<ol><li>Ordered item 1</li><li>Ordered item 2</li></ol>
</body></html>";
                File.WriteAllText(htmlPath, sampleContent);
            }

            // Load the source HTML document
            Aspose.Html.HTMLDocument sourceDoc = new Aspose.Html.HTMLDocument(htmlPath);

            // Create a new empty document to hold the selected subset
            string emptyHtml = "<html><head></head><body></body></html>";
            Aspose.Html.HTMLDocument subsetDoc = new Aspose.Html.HTMLDocument(emptyHtml, "about:blank");

            // Get the body element of the subset document
            Aspose.Html.Dom.Element subsetBody = subsetDoc.Body;

            // Select only <p>, <ul>, and <ol> elements from the source document
            Aspose.Html.Collections.NodeList selectedNodes = sourceDoc.QuerySelectorAll("p, ul, ol");

            // Clone each selected node and append it to the subset document's body
            for (int i = 0; i < selectedNodes.Length; i++)
            {
                Aspose.Html.Dom.Node node = selectedNodes[i];
                Aspose.Html.Dom.Node clone = node.CloneNode(true);
                subsetBody.AppendChild(clone);
            }

            // Set up Markdown conversion options (optional features)
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            // Convert the subset HTML document to Markdown and save to file
            Aspose.Html.Converters.Converter.ConvertHTML(subsetDoc, options, outputPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}