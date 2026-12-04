// For a supplied Markdown document, replace a paragraph's Text node with a sequence of Text, Emphasis, and Text nodes, then save.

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

            // Create a paragraph element
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");

            // Add an initial text node (to be replaced)
            Aspose.Html.Dom.Text originalText = document.CreateTextNode("Original text");
            paragraph.AppendChild(originalText);

            // Append the paragraph to the body
            body.AppendChild(paragraph);

            // Replace the original text node with a sequence: Text, Emphasis, Text
            paragraph.RemoveChild(originalText);

            // First text node
            Aspose.Html.Dom.Text text1 = document.CreateTextNode("Hello ");

            // Emphasis element with its own text node
            Aspose.Html.HTMLElement em = (Aspose.Html.HTMLElement)document.CreateElement("em");
            Aspose.Html.Dom.Text emText = document.CreateTextNode("world");
            em.AppendChild(emText);

            // Second text node
            Aspose.Html.Dom.Text text2 = document.CreateTextNode("!");

            // Append the new nodes to the paragraph
            paragraph.AppendChild(text1);
            paragraph.AppendChild(em);
            paragraph.AppendChild(text2);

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