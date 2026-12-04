// Load HTML, create a span with id, set its TextContent, insert after an existing paragraph, and save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>First paragraph.</p></body></html>";

            // Load HTML from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Find the first paragraph element
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length == 0)
                throw new InvalidOperationException("No paragraph element found.");

            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)paragraphs[0];

            // Create a new span element with an id and set its text content
            Aspose.Html.HTMLElement span = (Aspose.Html.HTMLElement)document.CreateElement("span");
            span.SetAttribute("id", "mySpan");
            span.TextContent = "Inserted span text";

            // Insert the span after the existing paragraph
            // InsertBefore with reference to the next sibling of the paragraph (may be null)
            body.InsertBefore(span, paragraph.NextSibling);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}