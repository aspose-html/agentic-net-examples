// Load HTML, update a paragraph's TextContent to a new sentence, append an additional text node, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a paragraph to modify
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p id=\"mypara\">Old text.</p></body></html>";
            // Load HTML from string (use two-argument constructor)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the paragraph element by its ID
            Aspose.Html.Dom.Element element = document.GetElementById("mypara");
            Aspose.Html.HTMLParagraphElement paragraph = element as Aspose.Html.HTMLParagraphElement;
            if (paragraph == null)
                throw new InvalidOperationException("Paragraph element not found.");

            // Update the paragraph's text content
            paragraph.TextContent = "This is the new sentence.";

            // Append an additional text node
            Aspose.Html.Dom.Text additionalText = document.CreateTextNode(" Additional appended text.");
            paragraph.AppendChild(additionalText);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}