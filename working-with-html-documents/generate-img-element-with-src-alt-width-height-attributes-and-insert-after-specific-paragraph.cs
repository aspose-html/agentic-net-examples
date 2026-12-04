// Generate an img element with src, alt, width, and height attributes, and insert after a specific paragraph.

using System;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with two paragraphs
            string htmlContent = "<html><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";

            // Load HTML from string (use two-argument constructor to avoid file path interpretation)
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Get all paragraph elements
            HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // Ensure there is at least one paragraph to insert after
            if (paragraphs.Length >= 2)
            {
                // Create <img> element
                Element img = document.CreateElement("img");
                img.SetAttribute("src", "https://example.com/image.png");
                img.SetAttribute("alt", "Example Image");
                img.SetAttribute("width", "200");
                img.SetAttribute("height", "100");

                // Insert the image after the second paragraph
                Element secondParagraph = paragraphs[1];
                secondParagraph.ParentNode.InsertBefore(img, secondParagraph.NextSibling);
            }

            // Save the modified document
            HTMLSaveOptions saveOptions = new HTMLSaveOptions();
            document.Save("output.html", saveOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}