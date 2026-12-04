// Split a long paragraph into two separate nodes at the nearest sentence boundary.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a long paragraph
            string htmlContent = "<html><body><p>This is a very long paragraph intended to demonstrate how to split the text into two separate paragraph nodes at the nearest sentence boundary. The split should occur after a period that is closest to the middle of the paragraph, ensuring that both resulting paragraphs contain complete sentences.</p></body></html>";

            // Load the HTML document from the string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the first paragraph element
            var paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length == 0)
            {
                Console.WriteLine("No paragraph element found in the document.");
                return;
            }

            var originalParagraph = (Aspose.Html.HTMLParagraphElement)paragraphs[0];
            string fullText = originalParagraph.TextContent;

            // Determine split position at the nearest sentence boundary (period) to the middle
            int middle = fullText.Length / 2;
            int splitIndex = fullText.IndexOf('.', middle);
            if (splitIndex == -1)
            {
                // Fallback: split at the middle if no period found
                splitIndex = middle;
            }

            // Extract the two parts, preserving the period in the first part
            string firstPart = fullText.Substring(0, splitIndex + 1).Trim();
            string secondPart = fullText.Substring(splitIndex + 1).Trim();

            // Create two new paragraph elements
            var firstParagraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            firstParagraph.TextContent = firstPart;

            var secondParagraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            secondParagraph.TextContent = secondPart;

            // Insert the new paragraphs before the original and remove the original
            var parentNode = originalParagraph.ParentNode;
            parentNode.InsertBefore(firstParagraph, originalParagraph);
            parentNode.InsertBefore(secondParagraph, originalParagraph);
            parentNode.RemoveChild(originalParagraph);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}