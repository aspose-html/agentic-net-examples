// Load HTML, create a paragraph, set its TextContent, prepend it to the beginning of the body, and save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>Original content</p></body></html>";
            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a new paragraph element
            var paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            // Set its text content
            paragraph.TextContent = "Prepended paragraph";

            // Prepend the paragraph to the beginning of the body
            body.InsertBefore(paragraph, body.FirstChild);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}