// Create an empty HTMLDocument, insert a heading element, and save as title.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "title.html";

            var doc = new Aspose.Html.HTMLDocument();
            var body = doc.Body;

            var h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            var textNode = doc.CreateTextNode("Sample Heading");
            h1.AppendChild(textNode);

            body.AppendChild(h1);

            doc.Save(outputPath);
            Console.WriteLine($"HTML document saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}