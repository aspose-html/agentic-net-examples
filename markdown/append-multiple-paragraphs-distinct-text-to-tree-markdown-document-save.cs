// For a supplied Markdown document, append multiple paragraphs with distinct Text content to a tree and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            var document = new Aspose.Html.HTMLDocument();
            var body = document.Body;

            var paragraph1 = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            var text1 = document.CreateTextNode("First paragraph content.");
            paragraph1.AppendChild(text1);
            body.AppendChild(paragraph1);

            var paragraph2 = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            var text2 = document.CreateTextNode("Second paragraph content.");
            paragraph2.AppendChild(text2);
            body.AppendChild(paragraph2);

            var paragraph3 = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            var text3 = document.CreateTextNode("Third paragraph content.");
            paragraph3.AppendChild(text3);
            body.AppendChild(paragraph3);

            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}