// Wrap each paragraph element inside a div with a specific CSS class for layout control.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><head><title>Sample</title></head><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";
            // Load HTML document from inline content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Get all <p> elements
            HTMLCollection pCollection = document.GetElementsByTagName("p");
            // Copy paragraphs to a list to avoid collection modification issues
            List<HTMLElement> paragraphs = new List<HTMLElement>();
            for (int i = 0; i < pCollection.Length; i++)
            {
                paragraphs.Add((HTMLElement)pCollection[i]);
            }

            // Wrap each paragraph inside a <div class="paragraph-wrapper">
            foreach (HTMLElement paragraph in paragraphs)
            {
                // Create <div> element
                Element div = document.CreateElement("div");
                div.SetAttribute("class", "paragraph-wrapper");

                // Insert the <div> before the paragraph
                Node parent = paragraph.ParentNode;
                parent.InsertBefore(div, paragraph);
                // Move the paragraph inside the new <div>
                div.AppendChild(paragraph);
            }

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