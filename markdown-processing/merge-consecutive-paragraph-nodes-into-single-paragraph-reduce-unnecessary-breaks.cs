// Merge consecutive paragraph nodes into a single paragraph to reduce unnecessary breaks.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with consecutive paragraphs
            string htmlContent = "<html><body>" +
                                 "<p>First paragraph.</p>" +
                                 "<p>Second paragraph.</p>" +
                                 "<div>Some other content.</div>" +
                                 "<p>Third paragraph.</p>" +
                                 "<p>Fourth paragraph.</p>" +
                                 "</body></html>";

            // Load HTML from string (inline content)
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Iterate over child nodes and merge consecutive <p> elements
            var childNodes = body.ChildNodes; // Aspose.Html.Collections.NodeList
            for (int i = 0; i < childNodes.Length - 1; i++)
            {
                var currentNode = childNodes[i] as Aspose.Html.HTMLElement;
                var nextNode = childNodes[i + 1] as Aspose.Html.HTMLElement;

                if (currentNode != null && nextNode != null &&
                    string.Equals(currentNode.TagName, "p", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(nextNode.TagName, "p", StringComparison.OrdinalIgnoreCase))
                {
                    // Merge the content of the next paragraph into the current one
                    string mergedContent = currentNode.InnerHTML + " " + nextNode.InnerHTML;
                    currentNode.InnerHTML = mergedContent;

                    // Remove the next paragraph from the DOM
                    body.RemoveChild(nextNode);

                    // After removal, stay at the same index to check for further consecutive paragraphs
                    i--;
                }
            }

            // Save the modified HTML to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "merged_output.html");
            doc.Save(outputPath);

            Console.WriteLine($"Merged HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}