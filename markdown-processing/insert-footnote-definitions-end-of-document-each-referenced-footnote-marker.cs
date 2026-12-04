// Insert footnote definitions at the end of the document for each referenced footnote marker.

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
            // Sample HTML content with footnote markers
            string htmlContent = @"
                <html>
                    <head><title>Sample Document</title></head>
                    <body>
                        <p>This is a sentence with a footnote<sup id='fn1'>[1]</sup>.</p>
                        <p>Another sentence with another footnote<sup id='fn2'>[2]</sup>.</p>
                    </body>
                </html>";

            // Load the HTML document from the inline content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Find all footnote markers (using <sup> elements)
            HTMLCollection footnoteMarkers = document.GetElementsByTagName("sup");

            // Insert footnote definitions at the end of the document body
            for (int i = 0; i < footnoteMarkers.Length; i++)
            {
                // Cast to HTMLElement to access properties
                HTMLElement supElement = footnoteMarkers[i] as HTMLElement;
                if (supElement == null)
                    continue;

                // Determine an identifier for the footnote
                string footnoteId = !string.IsNullOrEmpty(supElement.Id) ? supElement.Id : $"fn{i + 1}";

                // Create a paragraph element with the footnote definition
                HTMLElement paragraph = document.CreateElement("p") as HTMLElement;
                paragraph.TextContent = $"Footnote {footnoteId}: definition placeholder.";

                // Append the paragraph to the document body
                document.Body.AppendChild(paragraph);
            }

            // Define output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}