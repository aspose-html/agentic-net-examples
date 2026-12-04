// Create a text node with sample text, append to a new h2 element, and save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.html";

            // Create a new HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Create an <h2> element
            Aspose.Html.HTMLHeadingElement h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");

            // Create a text node with sample text
            Aspose.Html.Dom.Text textNode = doc.CreateTextNode("Sample heading text");

            // Append the text node to the <h2> element
            h2.AppendChild(textNode);

            // Append the <h2> element to the body
            body.AppendChild(h2);

            // Save the document to a file
            doc.Save(outputPath);

            Console.WriteLine($"HTML document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}