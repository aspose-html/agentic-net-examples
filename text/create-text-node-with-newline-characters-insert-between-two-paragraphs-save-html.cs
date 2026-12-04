// Create a text node containing newline characters, insert between two paragraphs, and save the HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument();
            var body = document.Body;

            var p1 = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            var txt1 = document.CreateTextNode("First paragraph.");
            p1.AppendChild(txt1);
            body.AppendChild(p1);

            var p2 = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            var txt2 = document.CreateTextNode("Second paragraph.");
            p2.AppendChild(txt2);
            body.AppendChild(p2);

            var newlineText = document.CreateTextNode("\n\n");
            body.InsertBefore(newlineText, p2);

            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}