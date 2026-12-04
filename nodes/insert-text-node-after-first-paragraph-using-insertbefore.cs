// Insert a TEXT node after the first paragraph using InsertBefore and save as text_inserted.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument();
            var body = document.Body;

            var paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            var paraText = document.CreateTextNode("First paragraph.");
            paragraph.AppendChild(paraText);
            body.AppendChild(paragraph);

            var insertedText = document.CreateTextNode("Inserted after first paragraph.");
            Aspose.Html.Dom.Node referenceNode = paragraph.NextSibling;
            body.InsertBefore(insertedText, referenceNode);

            string outputPath = "text_inserted.html";
            document.Save(outputPath);
            System.Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}