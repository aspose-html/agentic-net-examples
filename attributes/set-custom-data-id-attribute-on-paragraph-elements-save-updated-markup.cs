// Set a custom data-id attribute on each paragraph element and save the updated markup.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Add sample paragraphs with custom data-id attributes
            for (int i = 1; i <= 3; i++)
            {
                // Create a <p> element
                Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");

                // Set custom data-id attribute
                paragraph.SetAttribute("data-id", i.ToString());

                // Add text content to the paragraph
                Aspose.Html.Dom.Text textNode = document.CreateTextNode($"Paragraph {i}");
                paragraph.AppendChild(textNode);

                // Append the paragraph to the body
                body.AppendChild(paragraph);
            }

            // Save the updated markup to a file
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