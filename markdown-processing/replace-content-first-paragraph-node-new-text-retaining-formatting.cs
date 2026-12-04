// Replace the content of the first paragraph node with new text while retaining its formatting.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>Old <strong>bold</strong> text.</p><p>Second paragraph.</p></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all paragraph elements
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length == 0)
            {
                Console.WriteLine("No paragraph elements found.");
                return;
            }

            // First paragraph element
            var firstParagraph = (Aspose.Html.HTMLElement)paragraphs[0];

            // Replace the first text node inside the paragraph while keeping other child nodes (e.g., formatting tags)
            bool replaced = false;
            for (int i = 0; i < firstParagraph.ChildNodes.Length; i++)
            {
                Aspose.Html.Dom.Node child = firstParagraph.ChildNodes[i];
                if (child.NodeType == Aspose.Html.Dom.Node.TEXT_NODE)
                {
                    Aspose.Html.Dom.Text newTextNode = document.CreateTextNode("New replaced text");
                    firstParagraph.ReplaceChild(newTextNode, child);
                    replaced = true;
                    break;
                }
            }

            if (!replaced)
            {
                // If no text node was found, simply prepend a new text node
                Aspose.Html.Dom.Text newTextNode = document.CreateTextNode("New replaced text");
                firstParagraph.InsertBefore(newTextNode, firstParagraph.FirstChild);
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