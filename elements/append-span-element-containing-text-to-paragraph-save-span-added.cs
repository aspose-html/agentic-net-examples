// Append a SPAN element containing text to a paragraph and save as span_added.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Get the body element
            var body = document.Body;

            // Create a paragraph element
            var paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");

            // Add initial text to the paragraph
            var paragraphText = document.CreateTextNode("This is a paragraph. ");
            paragraph.AppendChild(paragraphText);

            // Create a span element
            var span = (Aspose.Html.HTMLElement)document.CreateElement("span");

            // Add text to the span
            var spanText = document.CreateTextNode("Added span text.");
            span.AppendChild(spanText);

            // Append the span to the paragraph
            paragraph.AppendChild(span);

            // Append the paragraph to the body
            body.AppendChild(paragraph);

            // Save the modified document
            document.Save("span_added.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}