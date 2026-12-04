// Convert HTML to Markdown while converting ordered lists only, using the List flag after selecting only ol elements.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string htmlPath = "sample.html";
            string markdownPath = "output.md";
            string tempHtmlPath = "temp_ol.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<p>Paragraph before list.</p>
<ol>
    <li>First item</li>
    <li>Second item</li>
</ol>
<ul>
    <li>Unordered item</li>
</ul>
<p>Paragraph after list.</p>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the original HTML document
            HTMLDocument sourceDoc = new HTMLDocument(htmlPath);

            // Create a new empty HTML document to hold only <ol> elements
            HTMLDocument olDoc = new HTMLDocument("<html><head></head><body></body></html>", "about:blank");

            // Select all ordered list elements
            var olNodes = sourceDoc.QuerySelectorAll("ol");
            for (int i = 0; i < olNodes.Length; i++)
            {
                var olElement = olNodes[i] as HTMLElement;
                if (olElement != null)
                {
                    // Clone the node and append to the new document's body
                    var cloned = olElement.CloneNode(true);
                    olDoc.Body.AppendChild(cloned);
                }
            }

            // Save the temporary HTML containing only ordered lists
            olDoc.Save(tempHtmlPath);

            // Configure Markdown conversion to include only lists
            MarkdownSaveOptions options = new MarkdownSaveOptions();
            options.Features = MarkdownFeatures.List;

            // Convert the temporary HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(tempHtmlPath, options, markdownPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + markdownPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}