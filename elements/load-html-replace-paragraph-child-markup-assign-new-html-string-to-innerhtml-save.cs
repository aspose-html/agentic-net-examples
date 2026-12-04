// Load HTML, replace a paragraph's child markup by assigning new HTML string to its InnerHTML, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>Original <b>bold</b> text.</p></body></html>";

            // Load HTML from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the first <p> element
            var paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length == 0)
            {
                Console.WriteLine("No paragraph elements found.");
                return;
            }

            var paragraph = (Aspose.Html.HTMLParagraphElement)paragraphs[0];

            // Replace the paragraph's inner HTML
            ((Aspose.Html.HTMLElement)paragraph).InnerHTML = "<span style='color:red'>Replaced content</span>";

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