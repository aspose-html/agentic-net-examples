// Build an HTMLDocument by creating a text node, appending it to the body, and saving as body.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "body.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("Hello, Aspose HTML!");
            document.Body.AppendChild(textNode);
            document.Save(outputPath);

            Console.WriteLine("HTML document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}