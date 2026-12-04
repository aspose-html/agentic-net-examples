// Clone an existing paragraph node, append the clone to the body, and save as cloneAdded.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a paragraph element and add some text
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            paragraph.SetAttribute("id", "original");
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("Original paragraph.");
            paragraph.AppendChild(textNode);

            // Append the original paragraph to the body
            body.AppendChild(paragraph);

            // Clone the paragraph (deep clone) and append the clone to the body
            Aspose.Html.HTMLParagraphElement clonedParagraph = (Aspose.Html.HTMLParagraphElement)paragraph.CloneNode(true);
            body.AppendChild(clonedParagraph);

            // Save the modified document
            string outputPath = "cloneAdded.html";
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}