// Convert only selected headings and lists from supplied local HTML to Markdown by copying that subset into an HTMLDocument before conversion.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input and output paths
            string sourcePath = "sample.html";
            string outputPath = "selected.md";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                    "<h1>Heading 1</h1>" +
                                    "<p>Some paragraph.</p>" +
                                    "<ul><li>List item A</li><li>List item B</li></ul>" +
                                    "<h2>Heading 2</h2>" +
                                    "<ol><li>Ordered 1</li><li>Ordered 2</li></ol>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml);
            }

            // Load the original HTML document
            Aspose.Html.HTMLDocument originalDoc = new Aspose.Html.HTMLDocument(sourcePath);

            // Create a new empty document to hold the selected subset
            Aspose.Html.HTMLDocument subsetDoc = new Aspose.Html.HTMLDocument(
                "<!DOCTYPE html><html><head></head><body></body></html>", "about:blank");

            // Select headings (h1‑h6) and list elements (ul, ol)
            Aspose.Html.Collections.NodeList selectedNodes = originalDoc.QuerySelectorAll(
                "h1, h2, h3, h4, h5, h6, ul, ol");

            // Copy each selected node into the subset document
            for (int i = 0; i < selectedNodes.Length; i++)
            {
                Aspose.Html.Dom.Node node = selectedNodes[i];
                Aspose.Html.Dom.Node imported = subsetDoc.ImportNode(node, true);
                subsetDoc.Body.AppendChild(imported);
            }

            // Convert the subset document to Markdown
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(subsetDoc, mdOptions, outputPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}