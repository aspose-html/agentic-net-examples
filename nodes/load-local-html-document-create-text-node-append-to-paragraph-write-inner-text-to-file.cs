// Load a local HTML document, create a text node with CreateTextNode('Sample text'), append it to a paragraph, and write the paragraph's inner text to a file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.HTMLElement body = document.Body;

            var paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("Sample text");

            paragraph.AppendChild(textNode);
            body.AppendChild(paragraph);

            string outputPath = "paragraph.txt";
            System.IO.File.WriteAllText(outputPath, paragraph.TextContent);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}