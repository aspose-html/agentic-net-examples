// For a supplied Markdown document, add a paragraph with Text "First line" followed by NewLineTrivia and Text "Second line" then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            // Create a new HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Get the body element
            var body = document.Body;

            // Create a paragraph element
            var paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");

            // Create text nodes
            var textFirst = document.CreateTextNode("First line");
            var textNewLine = document.CreateTextNode("\n");
            var textSecond = document.CreateTextNode("Second line");

            // Append text nodes to the paragraph
            paragraph.AppendChild(textFirst);
            paragraph.AppendChild(textNewLine);
            paragraph.AppendChild(textSecond);

            // Append paragraph to the body
            body.AppendChild(paragraph);

            // Save the document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}