// Create an empty HTML document, add a paragraph element, and save it as HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";
            var doc = new Aspose.Html.HTMLDocument();
            var body = doc.Body;
            var paragraph = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");
            var textNode = doc.CreateTextNode("Hello, Aspose.HTML!");
            paragraph.AppendChild(textNode);
            body.AppendChild(paragraph);
            doc.Save(outputPath);
            Console.WriteLine($"HTML document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}