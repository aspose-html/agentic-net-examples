// Insert a new paragraph before a target element using InsertBefore and save the result.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div id='target'>Original</div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var body = document.Body;

            var newParagraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            newParagraph.SetAttribute("class", "inserted");
            var textNode = document.CreateTextNode("This paragraph was inserted before the target element.");
            newParagraph.AppendChild(textNode);

            var targetElement = document.GetElementById("target");
            body.InsertBefore(newParagraph, targetElement);

            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}