// Add a blockquote element with quoted text to an empty HTMLDocument and save as blockquote.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "blockquote.html";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            Aspose.Html.HTMLElement blockquote = (Aspose.Html.HTMLElement)document.CreateElement("blockquote");
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("This is a quoted text.");

            blockquote.AppendChild(textNode);
            document.Body.AppendChild(blockquote);

            document.Save(outputPath);
            Console.WriteLine("HTML file saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}