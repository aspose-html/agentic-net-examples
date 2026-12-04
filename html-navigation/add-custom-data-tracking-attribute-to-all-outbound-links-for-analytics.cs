// Add a custom data‑tracking attribute to all outbound links for analytics purposes.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a few links
            string htmlContent = @"
                <html>
                    <head><title>Sample Page</title></head>
                    <body>
                        <a href=""https://example.com/page1"">External Link 1</a>
                        <a href=""/local/page2.html"">Internal Link</a>
                        <a href=""http://anotherdomain.org"">External Link 2</a>
                    </body>
                </html>";

            // Load the HTML content into a document
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Get all anchor elements
                HTMLCollection anchors = document.GetElementsByTagName("a");
                for (int i = 0; i < anchors.Length; i++)
                {
                    Node node = anchors[i];
                    if (node.NodeType == Node.ELEMENT_NODE)
                    {
                        HTMLElement element = (HTMLElement)node;
                        string href = element.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href) && (href.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                                                             href.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
                        {
                            // Add a custom data-tracking attribute with a new GUID
                            element.SetAttribute("data-tracking-id", Guid.NewGuid().ToString());
                        }
                    }
                }

                // Save the modified document to a file
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ModifiedSample.html");
                document.Save(outputPath);
                Console.WriteLine($"Modified HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}